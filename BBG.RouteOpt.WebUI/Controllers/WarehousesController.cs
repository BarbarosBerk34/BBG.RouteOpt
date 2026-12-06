using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Application.Warehouses;
using BBG.RouteOpt.WebUI.Authorization;
using BBG.RouteOpt.WebUI.Models.Warehouses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AppPermissions = BBG.RouteOpt.Application.Authorization.Permissions;

namespace BBG.RouteOpt.WebUI.Controllers;

[Authorize]
public class WarehousesController : Controller
{
    private readonly IWarehouseService _warehouseService;
    private readonly IPermissionEvaluator _permissionEvaluator;
    private readonly ILogger<WarehousesController> _logger;

    public WarehousesController(
        IWarehouseService warehouseService,
        IPermissionEvaluator permissionEvaluator,
        ILogger<WarehousesController> logger)
    {
        _warehouseService = warehouseService;
        _permissionEvaluator = permissionEvaluator;
        _logger = logger;
    }

    [HttpGet]
    [HasPermission(AppPermissions.Warehouses.View)]
    public async Task<IActionResult> Index()
    {
        var warehouses = await _warehouseService.GetAllAsync();

        var viewModel = new WarehouseListViewModel
        {
            Warehouses = warehouses,
            CanCreate = _permissionEvaluator.HasPermission(User, AppPermissions.Warehouses.Create),
            CanEdit = _permissionEvaluator.HasPermission(User, AppPermissions.Warehouses.Edit),
            CanDelete = _permissionEvaluator.HasPermission(User, AppPermissions.Warehouses.Delete),
            CanViewLayout = _permissionEvaluator.HasPermission(User, AppPermissions.WarehouseLayouts.View),
            CanManageLayout = _permissionEvaluator.HasPermission(User, AppPermissions.WarehouseLayouts.Manage)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Warehouses.View)]
    public async Task<IActionResult> Details(Guid id)
    {
        var warehouse = await _warehouseService.GetByIdAsync(id);
        if (warehouse == null)
        {
            TempData["ErrorMessage"] = "İstenen depo bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new WarehouseDetailsViewModel
        {
            Warehouse = warehouse,
            CanEdit = _permissionEvaluator.HasPermission(User, AppPermissions.Warehouses.Edit),
            CanDelete = _permissionEvaluator.HasPermission(User, AppPermissions.Warehouses.Delete),
            CanViewLayout = _permissionEvaluator.HasPermission(User, AppPermissions.WarehouseLayouts.View),
            CanManageLayout = _permissionEvaluator.HasPermission(User, AppPermissions.WarehouseLayouts.Manage)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Warehouses.Create)]
    public async Task<IActionResult> Create()
    {
        var model = new CreateWarehouseViewModel
        {
            AvailableTemplates = await GetTemplatesSelectListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Warehouses.Create)]
    public async Task<IActionResult> Create(CreateWarehouseViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableTemplates = await GetTemplatesSelectListAsync();
            return View(model);
        }

        var dto = new CreateWarehouseDto
        {
            WarehouseTemplateId = model.WarehouseTemplateId,
            Code = model.Code,
            Name = model.Name,
            Description = model.Description,
            RowCount = model.RowCount,
            ColumnCount = model.ColumnCount,
            Width = model.Width,
            Length = model.Length,
            IsActive = model.IsActive,
            InitializeDefaultGrid = model.InitializeDefaultGrid
        };

        var result = await _warehouseService.CreateAsync(dto, User.Identity?.Name);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            model.AvailableTemplates = await GetTemplatesSelectListAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = $"'{model.Code} - {model.Name}' deposu başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Details), new { id = result.Data });
    }

    [HttpGet]
    [HasPermission(AppPermissions.Warehouses.Edit)]
    public async Task<IActionResult> Edit(Guid id)
    {
        var warehouse = await _warehouseService.GetSummaryByIdAsync(id);
        if (warehouse == null)
        {
            TempData["ErrorMessage"] = "Düzenlenmek istenen depo bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var model = new EditWarehouseViewModel
        {
            Id = warehouse.Id,
            WarehouseTemplateId = warehouse.WarehouseTemplateId,
            Code = warehouse.Code,
            Name = warehouse.Name,
            Description = warehouse.Description,
            RowCount = warehouse.RowCount,
            ColumnCount = warehouse.ColumnCount,
            Width = warehouse.Width,
            Length = warehouse.Length,
            IsActive = warehouse.IsActive,
            ConfiguredCellCount = warehouse.ConfiguredCellCount,
            PickingLocationCount = warehouse.PickingLocationCount,
            ProductCount = warehouse.ProductCount,
            AvailableTemplates = await GetTemplatesSelectListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Warehouses.Edit)]
    public async Task<IActionResult> Edit(EditWarehouseViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableTemplates = await GetTemplatesSelectListAsync();
            return View(model);
        }

        var dto = new UpdateWarehouseDto
        {
            Id = model.Id,
            WarehouseTemplateId = model.WarehouseTemplateId,
            Code = model.Code,
            Name = model.Name,
            Description = model.Description,
            RowCount = model.RowCount,
            ColumnCount = model.ColumnCount,
            Width = model.Width,
            Length = model.Length,
            IsActive = model.IsActive
        };

        var result = await _warehouseService.UpdateAsync(dto, User.Identity?.Name);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            model.AvailableTemplates = await GetTemplatesSelectListAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = $"'{model.Code}' depo bilgileri başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Warehouses.Delete)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _warehouseService.DeleteAsync(id);
        var message = result.Succeeded
            ? "Depo başarıyla silindi."
            : (result.ErrorMessage ?? "Depo silinemedi.");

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

        return RedirectToAction(nameof(Index));
    }

    private bool IsAjaxRequest()
    {
        return string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
            || Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);
    }

    private async Task<List<SelectListItem>> GetTemplatesSelectListAsync()
    {
        var templates = await _warehouseService.GetTemplatesLookupAsync();
        return templates.Select(t => new SelectListItem
        {
            Value = t.Id.ToString(),
            Text = $"{t.Name} ({t.Code} - {t.RowCount}x{t.ColumnCount})"
        }).ToList();
    }
}
