using BBG.RouteOpt.Domain.Common;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Depo ızgara sistemindeki her bir ayrık koordinat hücresini temsil eder.
/// Aynı depo içerisinde satır (Row) ve sütun (Column) koordinatları benzersizdir.
/// </summary>
public class WarehouseCell : BaseEntity
{
    public Guid WarehouseId { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
    public WarehouseCellType CellType { get; set; } = WarehouseCellType.Walkway;
    public double XCoordinate { get; set; }
    public double YCoordinate { get; set; }
    public bool IsAccessible { get; set; } = true;
    public int? AisleNumber { get; set; }

    // Navigation properties
    public Warehouse Warehouse { get; set; } = null!;
    public ICollection<PickingLocation> PickingLocations { get; set; } = new List<PickingLocation>();
}
