using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Application.PickingLocations;
using BBG.RouteOpt.Application.Warehouses;
using BBG.RouteOpt.WebUI.Authorization;
using BBG.RouteOpt.WebUI.Models.PickingLocations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AppPermissions = BBG.RouteOpt.Application.Authorization.Permissions;

namespace BBG.RouteOpt.WebUI.Controllers;

[Authorize]
public class PickingLocationsController : Controller
{
    private readonly IPickingLocationService _pickingLocationService;
    private readonly IWarehouseService _warehouseService;
    private readonly IPermissionEvaluator _permissionEvaluator;
    private readonly ILogger<PickingLocationsController> _logger;

    public PickingLocationsController(
        IPickingLocationService pickingLocationService,
        IWarehouseService warehouseService,
        IPermissionEvaluator permissionEvaluator,
        ILogger<PickingLocationsController> logger)
    {
        _pickingLocationService = pickingLocationService;
        _warehouseService = warehouseService;
        _permissionEvaluator = permissionEvaluator;
        _logger = logger;
    }

    [HttpGet]
    [HasPermission(AppPermissions.PickingLocations.View)]
    public async Task<IActionResult> Index(Guid? warehouseId)
    {
        var locations = await _pickingLocationService.GetAllAsync(warehouseId);
        var warehouses = await _warehouseService.GetAllAsync();

        var viewModel = new PickingLocationListViewModel
        {
            SelectedWarehouseId = warehouseId,
            Locations = locations,
            AvailableWarehouses = warehouses.Select(w => new SelectListItem
            {
                Value = w.Id.ToString(),
                Text = $"{w.Code} — {w.Name}",
                Selected = warehouseId.HasValue && warehouseId.Value == w.Id
            }).ToList(),
            CanManage = _permissionEvaluator.HasPermission(User, AppPermissions.PickingLocations.Manage)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.PickingLocations.View)]
    public async Task<IActionResult> Details(Guid id)
    {
        var location = await _pickingLocationService.GetByIdAsync(id);
        if (location == null)
        {
            TempData["ErrorMessage"] = "İstenen toplama noktası bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new PickingLocationDetailsViewModel
        {
            Location = location,
            CanManage = _permissionEvaluator.HasPermission(User, AppPermissions.PickingLocations.Manage)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.PickingLocations.Manage)]
    public async Task<IActionResult> Create(Guid? warehouseId)
    {
        var warehouses = await _warehouseService.GetAllAsync();
        var selectedWarehouseId = warehouseId ?? warehouses.FirstOrDefault()?.Id ?? Guid.Empty;

        var availableCells = new List<SelectListItem>();
        if (selectedWarehouseId != Guid.Empty)
        {
            var cells = await _pickingLocationService.GetEligibleRackCellsAsync(selectedWarehouseId);
            availableCells = cells.Select(c => new SelectListItem
            {
                Value = c.CellId.ToString(),
                Text = c.DisplayText
            }).ToList();
        }

        var model = new CreatePickingLocationViewModel
        {
            WarehouseId = selectedWarehouseId,
            AvailableWarehouses = warehouses.Select(w => new SelectListItem
            {
                Value = w.Id.ToString(),
                Text = $"{w.Code} — {w.Name}",
                Selected = w.Id == selectedWarehouseId
            }).ToList(),
            AvailableCells = availableCells
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.PickingLocations.Manage)]
    public async Task<IActionResult> Create(CreatePickingLocationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCreateDropdownsAsync(model);
            return View(model);
        }

        var dto = new CreatePickingLocationDto
        {
            WarehouseId = model.WarehouseId,
            WarehouseCellId = model.WarehouseCellId,
            LocationCode = model.LocationCode,
            Aisle = model.Aisle,
            Rack = model.Rack,
            Shelf = model.Shelf,
            Position = model.Position,
            Side = model.Side,
            IsActive = model.IsActive
        };

        var result = await _pickingLocationService.CreateAsync(dto, User.Identity?.Name);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            await PopulateCreateDropdownsAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = $"'{model.LocationCode}' toplama noktası başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index), new { warehouseId = model.WarehouseId });
    }

    [HttpGet]
    [HasPermission(AppPermissions.PickingLocations.Manage)]
    public async Task<IActionResult> Edit(Guid id)
    {
        var location = await _pickingLocationService.GetByIdAsync(id);
        if (location == null)
        {
            TempData["ErrorMessage"] = "Düzenlenmek istenen toplama noktası bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var cells = await _pickingLocationService.GetEligibleRackCellsAsync(location.WarehouseId);

        var model = new EditPickingLocationViewModel
        {
            Id = location.Id,
            WarehouseId = location.WarehouseId,
            WarehouseName = $"{location.WarehouseCode} — {location.WarehouseName}",
            WarehouseCellId = location.WarehouseCellId,
            LocationCode = location.LocationCode,
            Aisle = location.Aisle,
            Rack = location.Rack,
            Shelf = location.Shelf,
            Position = location.Position,
            Side = location.Side,
            IsActive = location.IsActive,
            ProductCount = location.ProductCount,
            AvailableCells = cells.Select(c => new SelectListItem
            {
                Value = c.CellId.ToString(),
                Text = c.DisplayText,
                Selected = c.CellId == location.WarehouseCellId
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.PickingLocations.Manage)]
    public async Task<IActionResult> Edit(EditPickingLocationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var cells = await _pickingLocationService.GetEligibleRackCellsAsync(model.WarehouseId);
            model.AvailableCells = cells.Select(c => new SelectListItem
            {
                Value = c.CellId.ToString(),
                Text = c.DisplayText,
                Selected = c.CellId == model.WarehouseCellId
            }).ToList();
            return View(model);
        }

        var dto = new UpdatePickingLocationDto
        {
            Id = model.Id,
            WarehouseId = model.WarehouseId,
            WarehouseCellId = model.WarehouseCellId,
            LocationCode = model.LocationCode,
            Aisle = model.Aisle,
            Rack = model.Rack,
            Shelf = model.Shelf,
            Position = model.Position,
            Side = model.Side,
            IsActive = model.IsActive
        };

        var result = await _pickingLocationService.UpdateAsync(dto, User.Identity?.Name);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            var cells = await _pickingLocationService.GetEligibleRackCellsAsync(model.WarehouseId);
            model.AvailableCells = cells.Select(c => new SelectListItem
            {
                Value = c.CellId.ToString(),
                Text = c.DisplayText,
                Selected = c.CellId == model.WarehouseCellId
            }).ToList();
            return View(model);
        }

        TempData["SuccessMessage"] = $"'{model.LocationCode}' toplama noktası güncellendi.";
        return RedirectToAction(nameof(Index), new { warehouseId = model.WarehouseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.PickingLocations.Manage)]
    public async Task<IActionResult> Delete(Guid id, Guid? returnWarehouseId = null)
    {
        var location = await _pickingLocationService.GetByIdAsync(id);
        var result = await _pickingLocationService.DeleteAsync(id);
        var message = result.Succeeded
            ? (location != null ? $"'{location.LocationCode}' toplama noktası başarıyla silindi." : "Toplama noktası başarıyla silindi.")
            : (result.ErrorMessage ?? "Toplama noktası silinemedi.");

        if (IsAjaxRequest())
        {
            return Json(new
            {
                success = result.Succeeded,
                message
            });
        }

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = message;
        }
        else
        {
            TempData["SuccessMessage"] = message;
        }

        return RedirectToAction(nameof(Index), new { warehouseId = returnWarehouseId });
    }

    private bool IsAjaxRequest()
    {
        return string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
            || Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.PickingLocations.Manage)]
    public async Task<IActionResult> ToggleStatus(Guid id, Guid? returnWarehouseId)
    {
        var result = await _pickingLocationService.ToggleStatusAsync(id, User.Identity?.Name);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Toplama noktası durumu başarıyla güncellendi.";
        }

        return RedirectToAction(nameof(Index), new { warehouseId = returnWarehouseId });
    }

    [HttpGet]
    [HasPermission(AppPermissions.PickingLocations.View)]
    public async Task<IActionResult> GetEligibleCells(Guid warehouseId)
    {
        var cells = await _pickingLocationService.GetEligibleRackCellsAsync(warehouseId);
        return Json(cells);
    }

    [HttpGet]
    [HasPermission(AppPermissions.PickingLocations.View)]
    public async Task<IActionResult> GetCellLocations(Guid warehouseId, int row, int col)
    {
        var all = await _pickingLocationService.GetAllAsync(warehouseId);
        var matched = all.Where(l => l.CellRow == row && l.CellColumn == col).Select(l => new
        {
            id = l.Id,
            code = l.LocationCode,
            aisle = l.Aisle,
            rack = l.Rack,
            shelf = l.Shelf,
            position = l.Position,
            side = l.Side.ToString(),
            isActive = l.IsActive,
            productCount = l.ProductCount,
            orderLineCount = l.OrderLineCount
        }).ToList();

        return Json(matched);
    }

    private async Task PopulateCreateDropdownsAsync(CreatePickingLocationViewModel model)
    {
        var warehouses = await _warehouseService.GetAllAsync();
        model.AvailableWarehouses = warehouses.Select(w => new SelectListItem
        {
            Value = w.Id.ToString(),
            Text = $"{w.Code} — {w.Name}",
            Selected = w.Id == model.WarehouseId
        }).ToList();

        if (model.WarehouseId != Guid.Empty)
        {
            var cells = await _pickingLocationService.GetEligibleRackCellsAsync(model.WarehouseId);
            model.AvailableCells = cells.Select(c => new SelectListItem
            {
                Value = c.CellId.ToString(),
                Text = c.DisplayText,
                Selected = c.CellId == model.WarehouseCellId
            }).ToList();
        }
    }
}
