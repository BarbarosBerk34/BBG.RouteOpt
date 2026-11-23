using BBG.RouteOpt.Application.WarehouseLayouts;

namespace BBG.RouteOpt.Application.Warehouses;

/// <summary>
/// Depo detay sayfası için zenginleştirilmiş veri aktarım nesnesi.
/// </summary>
public class WarehouseDetailDto : WarehouseDto
{
    public int WalkwayCount { get; set; }
    public int StorageRackCount { get; set; }
    public int ObstacleCount { get; set; }
    public int DepotCount { get; set; }
    public int PackingStationCount { get; set; }

    public string? DepotCoordinateText { get; set; }
    public double CellWidth => ColumnCount > 0 ? Width / ColumnCount : 0;
    public double CellLength => RowCount > 0 ? Length / RowCount : 0;

    public IReadOnlyList<WarehouseCellDto> Cells { get; set; } = Array.Empty<WarehouseCellDto>();
}
