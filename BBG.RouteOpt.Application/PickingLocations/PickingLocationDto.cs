using BBG.RouteOpt.Application.Products;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.PickingLocations;

/// <summary>
/// Toplama noktası listeleme ve özet veri transfer nesnesi.
/// </summary>
public class PickingLocationDto
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;

    public Guid WarehouseCellId { get; set; }
    public int CellRow { get; set; }
    public int CellColumn { get; set; }
    public WarehouseCellType CellType { get; set; } = WarehouseCellType.StorageRack;
    public string CoordinateText => $"({CellRow}, {CellColumn})";

    public string LocationCode { get; set; } = string.Empty;
    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? Shelf { get; set; }
    public string? Position { get; set; }
    public LocationSide Side { get; set; }
    public string SideName => GetSideDisplayName(Side);
    public bool IsActive { get; set; }

    public int ProductCount { get; set; }
    public int OrderLineCount { get; set; }

    public bool CanDelete => ProductCount == 0 && OrderLineCount == 0;
    public bool CanDeactivate => ProductCount == 0;

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public static string GetSideDisplayName(LocationSide side) => side switch
    {
        LocationSide.None => "Yönsüz",
        LocationSide.Left => "Sol Raf",
        LocationSide.Right => "Sağ Raf",
        _ => side.ToString()
    };
}
