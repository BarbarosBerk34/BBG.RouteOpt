using BBG.RouteOpt.Domain.Common;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Standartlaştırılmış veya deneysel depo yerleşim şablonu.
/// Yeni depoların türetilmesinde ve akademik kıyaslama (benchmarking) senaryolarında temel alınır.
/// </summary>
public class WarehouseTemplate : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    public double AisleWidth { get; set; }
    public double CellWidth { get; set; }
    public double CellLength { get; set; }
    public string? LayoutConfigJson { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
    public ICollection<ExperimentScenario> ExperimentScenarios { get; set; } = new List<ExperimentScenario>();
}
