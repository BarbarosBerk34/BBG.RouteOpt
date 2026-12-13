using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Application.Orders;
using BBG.RouteOpt.Application.Warehouses;
using BBG.RouteOpt.Domain.Enums;
using BBG.RouteOpt.WebUI.Authorization;
using BBG.RouteOpt.WebUI.Models.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AppPermissions = BBG.RouteOpt.Application.Authorization.Permissions;

namespace BBG.RouteOpt.WebUI.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IWarehouseService _warehouseService;
    private readonly IPermissionEvaluator _permissionEvaluator;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderService orderService,
        IWarehouseService warehouseService,
        IPermissionEvaluator permissionEvaluator,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _warehouseService = warehouseService;
        _permissionEvaluator = permissionEvaluator;
        _logger = logger;
    }

    [HttpGet]
    [HasPermission(AppPermissions.Orders.View)]
    public async Task<IActionResult> Index(
        Guid? warehouseId,
        OrderStatus? status,
        int? priority,
        string? searchTerm,
        DateTime? startDate,
        DateTime? endDate)
    {
        var filter = new OrderFilterDto
        {
            WarehouseId = warehouseId,
            Status = status,
            Priority = priority,
            SearchTerm = searchTerm,
            StartDate = startDate,
            EndDate = endDate
        };

        var orders = await _orderService.GetAllAsync(filter);
        var warehouses = await _warehouseService.GetAllAsync();

        var statuses = Enum.GetValues<OrderStatus>()
            .Select(s => new SelectListItem
            {
                Value = ((int)s).ToString(),
                Text = OrderDto.GetStatusDisplayName(s),
                Selected = status.HasValue && status.Value == s
            }).ToList();

        var priorities = new List<SelectListItem>
        {
            new("Düşük (1)", "1", priority == 1),
            new("Normal (2)", "2", priority == 2),
            new("Yüksek (3)", "3", priority == 3),
            new("Acil (4)", "4", priority == 4)
        };

        var viewModel = new OrderListViewModel
        {
            SelectedWarehouseId = warehouseId,
            SelectedStatus = status,
            SelectedPriority = priority,
            SearchTerm = searchTerm,
            StartDate = startDate,
            EndDate = endDate,
            Orders = orders,
            AvailableWarehouses = warehouses.Select(w => new SelectListItem
            {
                Value = w.Id.ToString(),
                Text = $"{w.Code} — {w.Name}",
                Selected = warehouseId.HasValue && warehouseId.Value == w.Id
            }).ToList(),
            AvailableStatuses = statuses,
            AvailablePriorities = priorities,
            CanCreate = _permissionEvaluator.HasPermission(User, AppPermissions.Orders.Create),
            CanEdit = _permissionEvaluator.HasPermission(User, AppPermissions.Orders.Edit),
            CanCancel = _permissionEvaluator.HasPermission(User, AppPermissions.Orders.Cancel),
            CanExecuteOptimization = _permissionEvaluator.HasPermission(User, AppPermissions.Optimizations.Execute)
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Orders.View)]
    public async Task<IActionResult> Details(Guid id)
    {
        var order = await _orderService.GetByIdAsync(id);
        if (order == null)
        {
            TempData["ErrorMessage"] = "İstenen sipariş bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new OrderDetailsViewModel
        {
            Order = order,
            CanEdit = _permissionEvaluator.HasPermission(User, AppPermissions.Orders.Edit) && order.CanEdit,
            CanCancel = _permissionEvaluator.HasPermission(User, AppPermissions.Orders.Cancel) && order.CanCancel,
            CanExecuteOptimization = _permissionEvaluator.HasPermission(User, AppPermissions.Optimizations.Execute) && order.IsReadyForRouting
        };

        return View(viewModel);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Orders.Create)]
    public async Task<IActionResult> Create(Guid? warehouseId)
    {
        var warehouses = await _warehouseService.GetAllAsync();
        var selectedWarehouseId = warehouseId ?? warehouses.FirstOrDefault()?.Id ?? Guid.Empty;

        var nextOrderNumber = string.Empty;
        var availableProducts = new List<OrderProductLookupDto>();

        if (selectedWarehouseId != Guid.Empty)
        {
            nextOrderNumber = await _orderService.GenerateNextOrderNumberAsync(selectedWarehouseId);
            availableProducts = (await _orderService.GetAvailableProductsAsync(selectedWarehouseId)).ToList();
        }

        var model = new CreateOrderViewModel
        {
            WarehouseId = selectedWarehouseId,
            OrderNumber = nextOrderNumber,
            Priority = 2,
            OrderDate = DateTime.UtcNow,
            AvailableWarehouses = warehouses.Select(w => new SelectListItem
            {
                Value = w.Id.ToString(),
                Text = $"{w.Code} — {w.Name}",
                Selected = w.Id == selectedWarehouseId
            }).ToList(),
            AvailableProducts = availableProducts
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Orders.Create)]
    public async Task<IActionResult> Create(CreateOrderViewModel model)
    {
        if (model.Lines == null || model.Lines.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Siparişte en az 1 adet ürün kalemi bulunmalıdır.");
        }

        if (ModelState.IsValid)
        {
            var dto = new CreateOrderDto
            {
                WarehouseId = model.WarehouseId,
                OrderNumber = model.OrderNumber?.Trim() ?? string.Empty,
                Priority = model.Priority,
                OrderDate = model.OrderDate,
                Notes = model.Notes?.Trim(),
                Lines = model.Lines!.Select((line, index) => new CreateOrderLineDto
                {
                    ProductId = line.ProductId,
                    Quantity = line.Quantity,
                    InitialSequence = index + 1
                }).ToList()
            };

            var result = await _orderService.CreateAsync(dto, User.Identity?.Name);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"'{dto.OrderNumber}' numaralı sipariş başarıyla oluşturuldu.";
                return RedirectToAction(nameof(Details), new { id = result.Data });
            }

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Sipariş oluşturulurken bir hata oluştu.");
        }

        // Dropdown ve ürünleri yeniden yükle
        var warehouses = await _warehouseService.GetAllAsync();
        model.AvailableWarehouses = warehouses.Select(w => new SelectListItem
        {
            Value = w.Id.ToString(),
            Text = $"{w.Code} — {w.Name}",
            Selected = w.Id == model.WarehouseId
        }).ToList();

        if (model.WarehouseId != Guid.Empty)
        {
            model.AvailableProducts = (await _orderService.GetAvailableProductsAsync(model.WarehouseId)).ToList();
        }

        return View(model);
    }

    [HttpGet]
    [HasPermission(AppPermissions.Orders.Edit)]
    public async Task<IActionResult> Edit(Guid id)
    {
        var order = await _orderService.GetByIdAsync(id);
        if (order == null)
        {
            TempData["ErrorMessage"] = "Düzenlenecek sipariş bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        if (!order.CanEdit)
        {
            TempData["ErrorMessage"] = $"Yalnızca 'Hazır' durumundaki siparişler düzenlenebilir. Bu siparişin durumu: {order.StatusName} (OR-08).";
            return RedirectToAction(nameof(Details), new { id });
        }

        var availableProducts = await _orderService.GetAvailableProductsAsync(order.WarehouseId);

        var model = new EditOrderViewModel
        {
            Id = order.Id,
            WarehouseId = order.WarehouseId,
            WarehouseCode = order.WarehouseCode,
            WarehouseName = order.WarehouseName,
            OrderNumber = order.OrderNumber,
            Status = order.Status,
            Priority = order.Priority,
            OrderDate = order.OrderDate,
            Notes = order.Notes,
            RowVersionBase64 = order.RowVersionBase64,
            AvailableProducts = availableProducts.ToList(),
            Lines = order.Lines.Select(l => new OrderLineItemInputModel
            {
                ProductId = l.ProductId,
                ProductSku = l.ProductSku,
                ProductName = l.ProductName,
                LocationCode = l.LocationCode,
                CoordinateText = l.CellCoordinateText,
                Quantity = l.Quantity,
                InitialSequence = l.InitialSequence,
                UnitWeight = l.UnitWeight,
                UnitVolume = l.UnitVolume
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Orders.Edit)]
    public async Task<IActionResult> Edit(Guid id, EditOrderViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (model.Lines == null || model.Lines.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Siparişte en az 1 adet ürün kalemi bulunmalıdır.");
        }

        if (ModelState.IsValid)
        {
            byte[]? rowVersion = null;
            if (!string.IsNullOrEmpty(model.RowVersionBase64))
            {
                try
                {
                    rowVersion = Convert.FromBase64String(model.RowVersionBase64);
                }
                catch
                {
                    // geçersiz format
                }
            }

            var dto = new UpdateOrderDto
            {
                Id = id,
                Priority = model.Priority,
                OrderDate = model.OrderDate,
                Notes = model.Notes?.Trim(),
                RowVersion = rowVersion,
                Lines = model.Lines!.Select((line, index) => new UpdateOrderLineDto
                {
                    ProductId = line.ProductId,
                    Quantity = line.Quantity,
                    InitialSequence = index + 1
                }).ToList()
            };

            var result = await _orderService.UpdateAsync(dto, User.Identity?.Name);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"'{model.OrderNumber}' numaralı sipariş başarıyla güncellendi.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Sipariş güncellenirken bir hata oluştu.");
        }

        // Ürün listesini tekrar yükle
        model.AvailableProducts = (await _orderService.GetAvailableProductsAsync(model.WarehouseId)).ToList();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(AppPermissions.Orders.Cancel)]
    public async Task<IActionResult> Cancel(Guid id, string? reason)
    {
        var result = await _orderService.CancelAsync(id, reason, User.Identity?.Name);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Sipariş başarıyla iptal edildi.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetProductsByWarehouse(Guid warehouseId)
    {
        var products = await _orderService.GetAvailableProductsAsync(warehouseId);
        return Json(products);
    }

    [HttpGet]
    public async Task<IActionResult> GetNextOrderNumber(Guid warehouseId)
    {
        var nextNumber = await _orderService.GenerateNextOrderNumberAsync(warehouseId);
        return Json(new { orderNumber = nextNumber });
    }
}
