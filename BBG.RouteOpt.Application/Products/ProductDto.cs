namespace BBG.RouteOpt.Application.Products;

/// <summary>
/// Toplama noktası detayında veya ilişkili listelerde gösterilecek özet ürün bilgisi.
/// </summary>
public class ProductSummaryDto
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public double Weight { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Ürün listeleme ve genel tablo gösterimi için veri transfer nesnesi.
/// </summary>
public class ProductDto
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;

    public Guid PickingLocationId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public string PickingLocationCode => LocationCode;
    public int CellRow { get; set; }
    public int CellColumn { get; set; }
    public string CellCoordinateText { get; set; } = string.Empty;
    public bool IsLocationActive { get; set; }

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
    public bool IsActive { get; set; }

    public int OrderLineCount { get; set; }
    public bool CanDelete => OrderLineCount == 0;

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
