using System.Security.Claims;
using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Application.Optimizations;
using BBG.RouteOpt.Application.Warehouses;
using BBG.RouteOpt.Domain.Enums;
using BBG.RouteOpt.WebUI.Authorization;
using BBG.RouteOpt.WebUI.Models.Optimizations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AppPermissions = BBG.RouteOpt.Application.Authorization.Permissions;

namespace BBG.RouteOpt.WebUI.Controllers;

[Authorize]
public class OptimizationsController : Controller
{
    private readonly IOptimizationPersistenceService _optimizationService;
    private readonly IWarehouseService _warehouseService;
    private readonly IPermissionEvaluator _permissionEvaluator;
    private readonly ILogger<OptimizationsController> _logger;

    public OptimizationsController(
        IOptimizationPersistenceService optimizationService,
        IWarehouseService warehouseService,
        IPermissionEvaluator permissionEvaluator,
        ILogger<OptimizationsController> logger)
    {
        _optimizationService = optimizationService;
        _warehouseService = warehouseService;
        _permissionEvaluator = permissionEvaluator;
        _logger = logger;
    }

    [HttpGet]
    [HasPermission(AppPermissions.Optimizations.View)]
    public async Task<IActionResult> Index(
        Guid? warehouseId,
        string? orderNumber,
        DateTime? startDate,
        DateTime? endDate,
        OptimizationStatus? status)
    {
        var filter = new OptimizationRunFilterDto
        {
            WarehouseId = warehouseId,
            OrderNumber = orderNumber,
            StartDate = startDate,
            EndDate = endDate,
            Status = status
        };

        var runs = await _optimizationService.GetHistoryAsync(filter);
        var warehouses = await _warehouseService.GetAllAsync();

        var viewModel = new OptimizationIndexViewModel
        {
            Runs = runs,
            SelectedWarehouseId = warehouseId,
            OrderNumber = orderNumber,
            StartDate = startDate,
            EndDate = endDate,
            SelectedStatus = status,
            AvailableWarehouses = warehouses
                .OrderBy(w => w.Code)
                .Select(w => new SelectListItem
                {
                    Value = w.Id.ToString(),
                    Text = $"{w.Code} — {w.Name}",
                    Selected = warehouseId.HasValue && w.Id == warehouseId.Value
                }).ToList(),
            AvailableStatuses = new List<SelectListItem>
            {
                new("Tamamlandı", ((int)OptimizationStatus.Completed).ToString(), status == OptimizationStatus.Completed),
                new("Başarısız", ((int)OptimizationStatus.Failed).ToString(), status == OptimizationStatus.Failed),
                new("Beklemede", ((int)OptimizationStatus.Pending).ToString(), status == OptimizationStatus.Pending),
                new("Çalışıyor", ((int)OptimizationStatus.Running).ToString(), status == OptimizationStatus.Running)
            },
            CanExecute = _permissionEvaluator.HasPermission(User, AppPermissions.Optimizations.Execute),
            CanView = _permissionEvaluator.HasPermission(User, AppPermissions.Optimizations.View)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Optimizations.Execute)]
    public async Task<IActionResult> Create(Guid? warehouseId, Guid? orderId)
    {
        var warehouses = await _warehouseService.GetAllAsync();
        var allReadyOrders = await _optimizationService.GetReadyOrdersAsync();

        // Sipariş ID verilmişse deposunu otomatik belirle
        if (orderId.HasValue && !warehouseId.HasValue)
        {
            var matched = allReadyOrders.FirstOrDefault(o => o.OrderId == orderId.Value);
            if (matched != null)
            {
                warehouseId = matched.WarehouseId;
            }
        }

        // Depo seçilmemişse ilk aktif depoyu (tercihen hazır siparişi olanı) seç
        if (!warehouseId.HasValue)
        {
            warehouseId = allReadyOrders.FirstOrDefault()?.WarehouseId ?? warehouses.FirstOrDefault()?.Id;
        }

        var readyOrdersForWarehouse = warehouseId.HasValue
            ? allReadyOrders.Where(o => o.WarehouseId == warehouseId.Value).ToList()
            : new List<OptimizableOrderLookupDto>();

        var viewModel = new OptimizationCreateViewModel
        {
            SelectedWarehouseId = warehouseId,
            SelectedOrderId = orderId,
            IdempotencyKey = Guid.NewGuid().ToString("N"),
            AvailableWarehouses = warehouses
                .OrderBy(w => w.Code)
                .Select(w => new SelectListItem
                {
                    Value = w.Id.ToString(),
                    Text = $"{w.Code} — {w.Name}",
                    Selected = warehouseId.HasValue && w.Id == warehouseId.Value
                }).ToList(),
            ReadyOrders = readyOrdersForWarehouse,
            CanViewHistory = _permissionEvaluator.HasPermission(User, AppPermissions.Optimizations.View)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Optimizations.Execute)]
    public async Task<IActionResult> ReadyOrdersByWarehouse(Guid warehouseId)
    {
        if (warehouseId == Guid.Empty)
            return Json(Array.Empty<OptimizableOrderLookupDto>());

        var orders = await _optimizationService.GetReadyOrdersAsync(warehouseId);
        return Json(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Optimizations.Execute)]
    public async Task<IActionResult> Execute(ExecuteOptimizationRequestDto request)
    {
        if (request == null || request.OrderId == Guid.Empty)
        {
            TempData["ErrorMessage"] = "Optimizasyon çalıştırmak için geçerli bir sipariş seçilmelidir.";
            return RedirectToAction(nameof(Create), new { warehouseId = request?.WarehouseId });
        }

        Guid? currentUserId = null;
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userIdClaim, out var parsedId))
            currentUserId = parsedId;

        var currentUserName = User.Identity?.Name;
        var result = await _optimizationService.ExecuteAndSaveAsync(request, currentUserId, currentUserName);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Optimizasyon çalıştırılamadı.";
            return RedirectToAction(nameof(Create), new { warehouseId = request.WarehouseId, orderId = request.OrderId });
        }

        TempData["SuccessMessage"] = "Baseline, Nearest Neighbor ve NN + 2-opt algoritmaları başarıyla çalıştırıldı ve kaydedildi.";

        // Post/Redirect/Get — Kullanıcının View izni varsa detay ekranına yönlendir
        if (_permissionEvaluator.HasPermission(User, AppPermissions.Optimizations.View))
        {
            return RedirectToAction(nameof(Details), new { id = result.Data });
        }

        return RedirectToAction(nameof(Create), new { warehouseId = request.WarehouseId });
    }

    [HttpGet]
    [HasPermission(AppPermissions.Optimizations.View)]
    public async Task<IActionResult> Details(Guid id)
    {
        var detail = await _optimizationService.GetRunDetailAsync(id);
        if (detail == null)
        {
            TempData["ErrorMessage"] = "İstenen optimizasyon çalışması bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new OptimizationDetailsViewModel
        {
            Detail = detail,
            CanExecute = _permissionEvaluator.HasPermission(User, AppPermissions.Optimizations.Execute),
            CanViewOrders = _permissionEvaluator.HasPermission(User, AppPermissions.Orders.View),
            ReRunIdempotencyKey = Guid.NewGuid().ToString("N")
        };

        return View(viewModel);
    }
}
