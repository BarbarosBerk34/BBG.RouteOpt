using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Application.PickingLocations;
using BBG.RouteOpt.Application.Products;
using BBG.RouteOpt.Application.Warehouses;
using BBG.RouteOpt.WebUI.Authorization;
using BBG.RouteOpt.WebUI.Models.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AppPermissions = BBG.RouteOpt.Application.Authorization.Permissions;

namespace BBG.RouteOpt.WebUI.Controllers;

[Authorize]
public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly IPickingLocationService _pickingLocationService;
    private readonly IWarehouseService _warehouseService;
    private readonly IPermissionEvaluator _permissionEvaluator;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductService productService,
        IPickingLocationService pickingLocationService,
        IWarehouseService warehouseService,
        IPermissionEvaluator permissionEvaluator,
        ILogger<ProductsController> logger)
    {
        _productService = productService;
        _pickingLocationService = pickingLocationService;
        _warehouseService = warehouseService;
        _permissionEvaluator = permissionEvaluator;
        _logger = logger;
    }

    [HttpGet]
    [HasPermission(AppPermissions.Products.View)]
    public async Task<IActionResult> Index(
        Guid? warehouseId,
        Guid? locationId,
        string? searchTerm,
        string? category,
        bool? isActive)
    {
        var filter = new ProductFilterDto
        {
            WarehouseId = warehouseId,
            PickingLocationId = locationId,
            SearchTerm = searchTerm,
            Category = category,
            IsActive = isActive
        };

        var products = await _productService.GetAllAsync(filter);
        var warehouses = await _warehouseService.GetAllAsync();
        var categories = await _productService.GetCategoriesAsync(warehouseId);

        var availableLocations = new List<SelectListItem>();
        if (warehouseId.HasValue)
        {
            var locations = await _pickingLocationService.GetLookupAsync(warehouseId.Value, onlyActive: false);
            availableLocations = locations.Select(l => new SelectListItem
            {
                Value = l.Id.ToString(),
                Text = $"{l.LocationCode} ({l.CoordinateText})",
                Selected = locationId.HasValue && locationId.Value == l.Id
            }).ToList();
        }

        var viewModel = new ProductListViewModel
        {
            SelectedWarehouseId = warehouseId,
            SelectedLocationId = locationId,
            SearchTerm = searchTerm,
            SelectedCategory = category,
            SelectedStatus = isActive,
            Products = products,
            AvailableWarehouses = warehouses.Select(w => new SelectListItem
            {
                Value = w.Id.ToString(),
                Text = $"{w.Code} — {w.Name}",
                Selected = warehouseId.HasValue && warehouseId.Value == w.Id
            }).ToList(),
            AvailableLocations = availableLocations,
            AvailableCategories = categories.Select(c => new SelectListItem
            {
                Value = c,
                Text = c,
                Selected = category == c
            }).ToList(),
            CanCreate = _permissionEvaluator.HasPermission(User, AppPermissions.Products.Create),
            CanEdit = _permissionEvaluator.HasPermission(User, AppPermissions.Products.Edit),
            CanDelete = _permissionEvaluator.HasPermission(User, AppPermissions.Products.Delete)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Products.View)]
    public async Task<IActionResult> Details(Guid id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null)
        {
            TempData["ErrorMessage"] = "İstenen ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new ProductDetailsViewModel
        {
            Product = product,
            CanEdit = _permissionEvaluator.HasPermission(User, AppPermissions.Products.Edit),
            CanDelete = _permissionEvaluator.HasPermission(User, AppPermissions.Products.Delete)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Products.Create)]
    public async Task<IActionResult> Create(Guid? warehouseId)
    {
        var warehouses = await _warehouseService.GetAllAsync();
        var selectedWarehouseId = warehouseId ?? warehouses.FirstOrDefault()?.Id ?? Guid.Empty;

        var availableLocations = new List<SelectListItem>();
        if (selectedWarehouseId != Guid.Empty)
        {
            var locations = await _pickingLocationService.GetLookupAsync(selectedWarehouseId, onlyActive: true);
            availableLocations = locations.Select(l => new SelectListItem
            {
                Value = l.Id.ToString(),
                Text = $"{l.LocationCode} (Koor: {l.CoordinateText})"
            }).ToList();
        }

        var model = new CreateProductViewModel
        {
            WarehouseId = selectedWarehouseId,
            AvailableWarehouses = warehouses.Select(w => new SelectListItem
            {
                Value = w.Id.ToString(),
                Text = $"{w.Code} — {w.Name}",
                Selected = w.Id == selectedWarehouseId
            }).ToList(),
            AvailableLocations = availableLocations
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Products.Create)]
    public async Task<IActionResult> Create(CreateProductViewModel model)
    {
        if (ModelState.IsValid)
        {
            var dto = new CreateProductDto
            {
                WarehouseId = model.WarehouseId,
                PickingLocationId = model.PickingLocationId,
                Sku = model.Sku?.Trim() ?? string.Empty,
                Name = model.Name?.Trim() ?? string.Empty,
                Barcode = model.Barcode?.Trim(),
                Description = model.Description?.Trim(),
                Category = model.Category?.Trim(),
                Weight = model.Weight,
                Volume = model.Volume,
                Width = model.Width,
                Height = model.Height,
                Depth = model.Depth,
                IsActive = model.IsActive
            };

            var result = await _productService.CreateAsync(dto);
            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = $"'{dto.Sku}' kodlu ürün başarıyla oluşturuldu.";
                return RedirectToAction(nameof(Index), new { warehouseId = model.WarehouseId });
            }

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Ürün oluşturulurken bir hata oluştu.");
        }

        // Dropdown'ları yeniden yükle
        var warehouses = await _warehouseService.GetAllAsync();
        model.AvailableWarehouses = warehouses.Select(w => new SelectListItem
        {
            Value = w.Id.ToString(),
            Text = $"{w.Code} — {w.Name}",
            Selected = w.Id == model.WarehouseId
        }).ToList();

        if (model.WarehouseId != Guid.Empty)
        {
            var locations = await _pickingLocationService.GetLookupAsync(model.WarehouseId, onlyActive: true);
            model.AvailableLocations = locations.Select(l => new SelectListItem
            {
                Value = l.Id.ToString(),
                Text = $"{l.LocationCode} (Koor: {l.CoordinateText})",
                Selected = l.Id == model.PickingLocationId
            }).ToList();
        }

        return View(model);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Products.Edit)]
    public async Task<IActionResult> Edit(Guid id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null)
        {
            TempData["ErrorMessage"] = "Düzenlenecek ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var locations = await _pickingLocationService.GetLookupAsync(product.WarehouseId, onlyActive: false);

        var model = new EditProductViewModel
        {
            Id = product.Id,
            WarehouseId = product.WarehouseId,
            WarehouseName = $"{product.WarehouseCode} — {product.WarehouseName}",
            PickingLocationId = product.PickingLocationId,
            Sku = product.Sku,
            Name = product.Name,
            Barcode = product.Barcode,
            Description = product.Description,
            Category = product.Category,
            Weight = product.Weight,
            Volume = product.Volume,
            Width = product.Width,
            Height = product.Height,
            Depth = product.Depth,
            IsActive = product.IsActive,
            OrderLineCount = product.OrderLineCount,
            AvailableLocations = locations.Select(l => new SelectListItem
            {
                Value = l.Id.ToString(),
                Text = $"{l.LocationCode} ({l.CoordinateText}){(l.IsActive ? "" : " [Pasif]")}",
                Selected = l.Id == product.PickingLocationId
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Products.Edit)]
    public async Task<IActionResult> Edit(Guid id, EditProductViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            var dto = new UpdateProductDto
            {
                Id = id,
                WarehouseId = model.WarehouseId,
                PickingLocationId = model.PickingLocationId,
                Sku = model.Sku?.Trim() ?? string.Empty,
                Name = model.Name?.Trim() ?? string.Empty,
                Barcode = model.Barcode?.Trim(),
                Description = model.Description?.Trim(),
                Category = model.Category?.Trim(),
                Weight = model.Weight,
                Volume = model.Volume,
                Width = model.Width,
                Height = model.Height,
                Depth = model.Depth,
                IsActive = model.IsActive
            };

            var result = await _productService.UpdateAsync(dto);
            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = $"'{dto.Sku}' kodlu ürün başarıyla güncellendi.";
                return RedirectToAction(nameof(Index), new { warehouseId = model.WarehouseId });
            }

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Ürün güncellenirken bir hata oluştu.");
        }

        var locations = await _pickingLocationService.GetLookupAsync(model.WarehouseId, onlyActive: false);
        model.AvailableLocations = locations.Select(l => new SelectListItem
        {
            Value = l.Id.ToString(),
            Text = $"{l.LocationCode} ({l.CoordinateText}){(l.IsActive ? "" : " [Pasif]")}",
            Selected = l.Id == model.PickingLocationId
        }).ToList();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Products.Delete)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid? returnWarehouseId = null,
        Guid? returnLocationId = null,
        string? returnSearchTerm = null,
        string? returnCategory = null,
        bool? returnIsActive = null)
    {
        var product = await _productService.GetByIdAsync(id);
        var effectiveWarehouseId = returnWarehouseId ?? product?.WarehouseId;

        var result = await _productService.DeleteAsync(id);
        var message = result.IsSuccess
            ? (product != null ? $"'{product.Sku}' kodlu ürün başarıyla silindi." : "Ürün başarıyla silindi.")
            : (result.ErrorMessage ?? "Ürün silinemedi.");

        if (IsAjaxRequest())
        {
            return Json(new
            {
                success = result.IsSuccess,
                message
            });
        }

        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = message;
        }
        else
        {
            TempData["ErrorMessage"] = message;
        }

        return RedirectToAction(nameof(Index), new
        {
            warehouseId = effectiveWarehouseId,
            locationId = returnLocationId,
            searchTerm = returnSearchTerm,
            category = returnCategory,
            isActive = returnIsActive
        });
    }

    private bool IsAjaxRequest()
    {
        return string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
            || Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Products.Edit)]
    public async Task<IActionResult> ToggleStatus(Guid id)
    {
        var result = await _productService.ToggleStatusAsync(id);
        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Ürün durumu güncellendi.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetLocationsByWarehouse(Guid warehouseId, bool activeOnly = true)
    {
        var locations = await _pickingLocationService.GetLookupAsync(warehouseId, onlyActive: activeOnly);
        return Json(locations.Select(l => new
        {
            id = l.Id,
            code = l.LocationCode,
            displayText = $"{l.LocationCode} ({l.CoordinateText})",
            isActive = l.IsActive
        }));
    }
}
