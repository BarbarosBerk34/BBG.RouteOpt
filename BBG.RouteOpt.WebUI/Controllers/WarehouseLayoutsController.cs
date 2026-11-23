using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Application.Graph;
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
    private readonly IWarehouseGraphService _graphService;
    private readonly IPermissionEvaluator _permissionEvaluator;
    private readonly ILogger<WarehouseLayoutsController> _logger;

    public WarehouseLayoutsController(
        IWarehouseLayoutService layoutService,
        IWarehouseService warehouseService,
        IWarehouseGraphService graphService,
        IPermissionEvaluator permissionEvaluator,
        ILogger<WarehouseLayoutsController> logger)
    {
        _layoutService = layoutService;
        _warehouseService = warehouseService;
        _graphService = graphService;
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

    [HttpGet]
    [HasPermission(AppPermissions.WarehouseLayouts.View)]
    public async Task<IActionResult> Graph(Guid id)
    {
        var graphDto = await _graphService.GetGraphDtoAsync(id);
        if (graphDto == null)
        {
            TempData["ErrorMessage"] = "İstenen deponun graf analizi bilgisi bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new WarehouseLayoutGraphViewModel
        {
            GraphDto = graphDto,
            CanManage = _permissionEvaluator.HasPermission(User, AppPermissions.WarehouseLayouts.Manage)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.WarehouseLayouts.View)]
    public async Task<IActionResult> GraphData(Guid id)
    {
        var graphDto = await _graphService.GetGraphDtoAsync(id);
        if (graphDto == null)
        {
            return NotFound(new { success = false, message = "Depo graf verisi bulunamadı." });
        }

        return Json(graphDto);
    }

    [HttpGet]
    [HasPermission(AppPermissions.WarehouseLayouts.View)]
    public async Task<IActionResult> ValidateGraph(Guid id)
    {
        var graphResult = await _graphService.GetGraphAsync(id);
        if (graphResult == null)
        {
            return NotFound(new { success = false, message = "Depo grafı bulunamadı." });
        }

        return Json(new
        {
            success = true,
            isValid = graphResult.Validation.IsValid,
            validation = graphResult.Validation,
            statistics = graphResult.Statistics
        });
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
