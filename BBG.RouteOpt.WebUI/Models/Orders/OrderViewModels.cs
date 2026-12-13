using System.ComponentModel.DataAnnotations;
using BBG.RouteOpt.Application.Orders;
using BBG.RouteOpt.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BBG.RouteOpt.WebUI.Models.Orders;

public class OrderListViewModel
{
    public Guid? SelectedWarehouseId { get; set; }
    public OrderStatus? SelectedStatus { get; set; }
    public int? SelectedPriority { get; set; }
    public string? SearchTerm { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public IReadOnlyList<OrderDto> Orders { get; set; } = Array.Empty<OrderDto>();

    public List<SelectListItem> AvailableWarehouses { get; set; } = new();
    public List<SelectListItem> AvailableStatuses { get; set; } = new();
    public List<SelectListItem> AvailablePriorities { get; set; } = new();

    public int TotalOrdersCount => Orders.Count;
    public int ReadyOrdersCount => Orders.Count(o => o.Status == OrderStatus.Ready);
    public int InProgressOrdersCount => Orders.Count(o => o.Status == OrderStatus.InProgress);
    public int CompletedOrdersCount => Orders.Count(o => o.Status == OrderStatus.Completed);
    public int CancelledOrdersCount => Orders.Count(o => o.Status == OrderStatus.Cancelled);
    public int TotalItemsCount => Orders.Sum(o => o.TotalQuantity);
    public double TotalWeightCount => Orders.Sum(o => o.TotalWeight);

    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanCancel { get; set; }
    public bool CanExecuteOptimization { get; set; }
}

public class OrderDetailsViewModel
{
    public OrderDetailDto Order { get; set; } = null!;
    public bool CanEdit { get; set; }
    public bool CanCancel { get; set; }
    public bool CanExecuteOptimization { get; set; }
}

public class OrderLineItemInputModel
{
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? LocationCode { get; set; }
    public string? CoordinateText { get; set; }
    public int Quantity { get; set; } = 1;
    public int InitialSequence { get; set; }
    public double UnitWeight { get; set; }
    public double UnitVolume { get; set; }
}

public class CreateOrderViewModel
{
    [Required(ErrorMessage = "Depo seçimi zorunludur.")]
    [Display(Name = "Depo")]
    public Guid WarehouseId { get; set; }

    [Required(ErrorMessage = "Sipariş numarası zorunludur.")]
    [StringLength(50, ErrorMessage = "Sipariş numarası en fazla 50 karakter olabilir.")]
    [Display(Name = "Sipariş Numarası")]
    public string OrderNumber { get; set; } = string.Empty;

    [Range(1, 4, ErrorMessage = "Öncelik seviyesi 1 ile 4 arasında olmalıdır.")]
    [Display(Name = "Öncelik")]
    public int Priority { get; set; } = 2; // Normal

    [Required(ErrorMessage = "Sipariş tarihi zorunludur.")]
    [Display(Name = "Sipariş Tarihi")]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [StringLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir.")]
    [Display(Name = "Sipariş Notları")]
    public string? Notes { get; set; }

    public List<OrderLineItemInputModel> Lines { get; set; } = new();

    public List<SelectListItem> AvailableWarehouses { get; set; } = new();
    public List<OrderProductLookupDto> AvailableProducts { get; set; } = new();
}

public class EditOrderViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Depo")]
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;

    [Display(Name = "Sipariş Numarası")]
    public string OrderNumber { get; set; } = string.Empty;

    [Display(Name = "Sipariş Durumu")]
    public OrderStatus Status { get; set; }

    [Range(1, 4, ErrorMessage = "Öncelik seviyesi 1 ile 4 arasında olmalıdır.")]
    [Display(Name = "Öncelik")]
    public int Priority { get; set; }

    [Required(ErrorMessage = "Sipariş tarihi zorunludur.")]
    [Display(Name = "Sipariş Tarihi")]
    public DateTime OrderDate { get; set; }

    [StringLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir.")]
    [Display(Name = "Sipariş Notları")]
    public string? Notes { get; set; }

    /// <summary>
    /// Eşzamanlılık (RowVersion) takibi için Base64 formatında satır sürümü.
    /// </summary>
    public string RowVersionBase64 { get; set; } = string.Empty;

    public List<OrderLineItemInputModel> Lines { get; set; } = new();

    public List<OrderProductLookupDto> AvailableProducts { get; set; } = new();
}
