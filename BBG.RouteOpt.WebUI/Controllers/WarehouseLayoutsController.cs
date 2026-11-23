using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Application.WarehouseLayouts;
using BBG.RouteOpt.Application.Warehouses;
using BBG.RouteOpt.WebUI.Authorization;
using BBG.RouteOpt.WebUI.Models.WarehouseLayouts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppPermissions = BBG.RouteOpt.Application.Authorization.Permissions;

namespace BBG.RouteOpt.WebUI.Controllers;

[Authorize]
public class WarehouseLayoutsController : Controller
{
    private readonly IWarehouseLayoutService _layoutService;
    private readonly IWarehouseService _warehouseService;
    private readonly IPermissionEvaluator _permissionEvaluator;
    private readonly ILogger<WarehouseLayoutsController> _logger;

    public WarehouseLayoutsController(
        IWarehouseLayoutService layoutService,
        IWarehouseService warehouseService,
        IPermissionEvaluator permissionEvaluator,
        ILogger<WarehouseLayoutsController> logger)
    {
        _layoutService = layoutService;
        _warehouseService = warehouseService;
        _permissionEvaluator = permissionEvaluator;
        _logger = logger;
    }

    [HttpGet]
    [HasPermission(AppPermissions.WarehouseLayouts.View)]
    public async Task<IActionResult> Index()
    {
        var warehouses = await _warehouseService.GetAllAsync();

        var viewModel = new WarehouseLayoutIndexViewModel
        {
            Warehouses = warehouses,
            CanView = _permissionEvaluator.HasPermission(User, AppPermissions.WarehouseLayouts.View),
            CanManage = _permissionEvaluator.HasPermission(User, AppPermissions.WarehouseLayouts.Manage)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.WarehouseLayouts.View)]
    public async Task<IActionResult> Design(Guid id)
    {
        var layout = await _layoutService.GetLayoutAsync(id);
        if (layout == null)
        {
            TempData["ErrorMessage"] = "İstenen deponun yerleşim bilgisi bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new WarehouseLayoutDesignViewModel
        {
            Layout = layout,
            CanManage = _permissionEvaluator.HasPermission(User, AppPermissions.WarehouseLayouts.Manage)
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.WarehouseLayouts.Manage)]
    public async Task<IActionResult> Save([FromBody] SaveWarehouseLayoutDto request)
    {
        if (request == null || request.WarehouseId == Guid.Empty)
        {
            return Json(new { success = false, message = "Geçersiz yerleşim verisi gönderildi." });
        }

        var result = await _layoutService.SaveLayoutAsync(request, User.Identity?.Name);

        if (!result.Succeeded)
        {
            return Json(new
            {
                success = false,
                message = result.ErrorMessage,
                errors = result.Errors
            });
        }

        return Json(new
        {
            success = true,
            message = "Depo yerleşimi ve ızgara haritası başarıyla kaydedildi."
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.WarehouseLayouts.Manage)]
    public async Task<IActionResult> ResetDefault(Guid warehouseId)
    {
        var result = await _layoutService.ResetToDefaultLayoutAsync(warehouseId, User.Identity?.Name);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Yerleşim sıfırlanamadı.";
        }
        else
        {
            TempData["SuccessMessage"] = "Depo yerleşimi varsayılan koridor ve Depot düzenine sıfırlandı.";
        }

        return RedirectToAction(nameof(Design), new { id = warehouseId });
    }
}
