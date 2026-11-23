namespace BBG.RouteOpt.Application.Warehouses;

/// <summary>
/// Depo listeleme ve özet bilgileri için veri aktarım nesnesi.
/// </summary>
public class WarehouseDto
{
    public Guid Id { get; set; }
    public Guid? WarehouseTemplateId { get; set; }
    public string? TemplateName { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    public double Width { get; set; }
    public double Length { get; set; }
    public bool IsActive { get; set; }

    public int TotalExpectedCells => RowCount * ColumnCount;
    public int ConfiguredCellCount { get; set; }
    public int PickingLocationCount { get; set; }
    public int ProductCount { get; set; }
    public int OrderCount { get; set; }
    public int OptimizationRunCount { get; set; }
    public int ExperimentScenarioCount { get; set; }

    public bool HasDepot { get; set; }
    public bool IsLayoutComplete => ConfiguredCellCount == TotalExpectedCells && HasDepot;

    public bool CanDelete => PickingLocationCount == 0 &&
                             ProductCount == 0 &&
                             OrderCount == 0 &&
                             OptimizationRunCount == 0 &&
                             ExperimentScenarioCount == 0;

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
