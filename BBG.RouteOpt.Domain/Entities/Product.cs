using BBG.RouteOpt.Domain.Common;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Depoda tutulan ve siparişlerde yer alan ürün varlığı (SKU).
/// FR-003 ve BR-004 gereği her ürün, ilgili depoda tam olarak bir sabit toplama noktasıyla (PickingLocation) ilişkilidir.
/// </summary>
public class Product : BaseEntity
{
    public Guid WarehouseId { get; set; }
    public Guid PickingLocationId { get; set; }

    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public double Weight { get; set; }
    public double Volume { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double Depth { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Warehouse Warehouse { get; set; } = null!;
    public PickingLocation PickingLocation { get; set; } = null!;
    public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
}
