using BBG.RouteOpt.Domain.Common;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Depo içerisinde ürünlerin depolandığı ve sipariş toplayıcının ziyaret ettiği spesifik toplama noktası.
/// Bir ızgara hücresine (WarehouseCell) bağlıdır.
/// FR-003, BR-004 ve BR-005 gereği bir toplama noktasında birden fazla ürün (Product) bulunabilir.
/// </summary>
public class PickingLocation : BaseEntity
{
    public Guid WarehouseId { get; set; }
    public Guid WarehouseCellId { get; set; }

    public string LocationCode { get; set; } = string.Empty;
    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? Shelf { get; set; }
    public string? Position { get; set; }
    public LocationSide Side { get; set; } = LocationSide.None;
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Warehouse Warehouse { get; set; } = null!;
    public WarehouseCell WarehouseCell { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
}
