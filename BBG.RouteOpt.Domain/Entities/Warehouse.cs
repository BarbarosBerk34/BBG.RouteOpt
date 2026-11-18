using BBG.RouteOpt.Domain.Common;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Fiziksel veya sanal depo yapısını temsil eder.
/// Izgara hücrelerinden (WarehouseCell), toplama lokasyonlarından (PickingLocation) ve ürünlerden (Product) oluşur.
/// </summary>
public class Warehouse : BaseEntity
{
    public Guid? WarehouseTemplateId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    public double Width { get; set; }
    public double Length { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public WarehouseTemplate? WarehouseTemplate { get; set; }
    public ICollection<WarehouseCell> Cells { get; set; } = new List<WarehouseCell>();
    public ICollection<PickingLocation> PickingLocations { get; set; } = new List<PickingLocation>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<OptimizationRun> OptimizationRuns { get; set; } = new List<OptimizationRun>();
    public ICollection<ExperimentScenario> ExperimentScenarios { get; set; } = new List<ExperimentScenario>();
}
