using BBG.RouteOpt.Application.Optimizations;
using BBG.RouteOpt.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BBG.RouteOpt.WebUI.Models.Optimizations;

public sealed class OptimizationIndexViewModel
{
    public IReadOnlyList<OptimizationRunListItemDto> Runs { get; set; } = Array.Empty<OptimizationRunListItemDto>();
    public Guid? SelectedWarehouseId { get; set; }
    public string? OrderNumber { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public OptimizationStatus? SelectedStatus { get; set; }

    public List<SelectListItem> AvailableWarehouses { get; set; } = new();
    public List<SelectListItem> AvailableStatuses { get; set; } = new();

    public bool CanExecute { get; set; }
    public bool CanView { get; set; }
}

public sealed class OptimizationCreateViewModel
{
    public Guid? SelectedWarehouseId { get; set; }
    public Guid? SelectedOrderId { get; set; }
    public string IdempotencyKey { get; set; } = Guid.NewGuid().ToString("N");

    public List<SelectListItem> AvailableWarehouses { get; set; } = new();
    public IReadOnlyList<OptimizableOrderLookupDto> ReadyOrders { get; set; } = Array.Empty<OptimizableOrderLookupDto>();

    public double DefaultImprovementEpsilon { get; set; } = 1e-6;
    public int DefaultMaxIterations { get; set; } = 1000;
    public bool CanViewHistory { get; set; }
}

public sealed class OptimizationDetailsViewModel
{
    public OptimizationRunDetailDto Detail { get; set; } = null!;
    public bool CanExecute { get; set; }
    public bool CanViewOrders { get; set; }
    public string ReRunIdempotencyKey { get; set; } = Guid.NewGuid().ToString("N");
}
