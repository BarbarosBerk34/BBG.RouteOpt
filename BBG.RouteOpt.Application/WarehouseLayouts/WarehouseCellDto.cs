using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.WarehouseLayouts;

/// <summary>
/// Depo ızgara hücresi için veri aktarım nesnesi.
/// </summary>
public class WarehouseCellDto
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
    public WarehouseCellType CellType { get; set; }
    public string CellTypeName => GetCellTypeDisplayName(CellType);
    public double XCoordinate { get; set; }
    public double YCoordinate { get; set; }
    public bool IsAccessible { get; set; }
    public int? AisleNumber { get; set; }
    public int PickingLocationCount { get; set; }
    public bool HasPickingLocations => PickingLocationCount > 0;

    public static string GetCellTypeDisplayName(WarehouseCellType type) => type switch
    {
        WarehouseCellType.Walkway => "Koridor",
        WarehouseCellType.StorageRack => "Depolama Rafı",
        WarehouseCellType.Obstacle => "Engel",
        WarehouseCellType.Depot => "Depo Başlangıç Noktası (Depot)",
        WarehouseCellType.PackingStation => "Paketleme İstasyonu",
        _ => type.ToString()
    };
}
