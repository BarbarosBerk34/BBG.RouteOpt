namespace BBG.RouteOpt.Application.WarehouseLayouts;

/// <summary>
/// Depo yerleşimi ve ızgara haritası için veri aktarım nesnesi.
/// </summary>
public class WarehouseLayoutDto
{
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    public double Width { get; set; }
    public double Length { get; set; }

    public double CellWidth => ColumnCount > 0 ? Width / ColumnCount : 0;
    public double CellLength => RowCount > 0 ? Length / RowCount : 0;

    public int TotalGridCells => RowCount * ColumnCount;
    public int ConfiguredCellCount => Cells.Count;

    public int WalkwayCount { get; set; }
    public int StorageRackCount { get; set; }
    public int ObstacleCount { get; set; }
    public int DepotCount { get; set; }
    public int PackingStationCount { get; set; }

    public bool HasSingleDepot => DepotCount == 1;
    public bool IsGridFullyPopulated => ConfiguredCellCount == TotalGridCells;
    public bool IsValid => HasSingleDepot && IsGridFullyPopulated && ValidationErrors.Count == 0;

    public IReadOnlyList<string> ValidationErrors { get; set; } = Array.Empty<string>();
    public IReadOnlyList<WarehouseCellDto> Cells { get; set; } = Array.Empty<WarehouseCellDto>();
}
