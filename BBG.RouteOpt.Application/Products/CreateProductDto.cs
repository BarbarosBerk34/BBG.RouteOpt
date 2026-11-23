using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.Products;

/// <summary>
/// Ürün detay sayfası ve önizleme paneli için zenginleştirilmiş veri aktarım nesnesi.
/// </summary>
public class ProductDetailDto : ProductDto
{
    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? Shelf { get; set; }
    public string? Position { get; set; }
    public LocationSide Side { get; set; }
    public string SideName => Side switch
    {
        LocationSide.None => "Yönsüz",
        LocationSide.Left => "Sol Raf",
        LocationSide.Right => "Sağ Raf",
        _ => Side.ToString()
    };

    public double XCoordinate { get; set; }
    public double YCoordinate { get; set; }
}

/// <summary>
/// Yeni ürün tanımlama komut/girdi modeli.
/// </summary>
public class CreateProductDto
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
}

/// <summary>
/// Ürün bilgisi ve toplama noktası güncelleme komut/girdi modeli.
/// </summary>
public class UpdateProductDto
{
    public Guid Id { get; set; }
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
    public bool IsActive { get; set; }
}

/// <summary>
/// Ürün listesi arama ve filtreleme parametreleri.
/// </summary>
public class ProductFilterDto
{
    public Guid? WarehouseId { get; set; }
    public Guid? PickingLocationId { get; set; }
    public string? SearchTerm { get; set; }
    public string? Category { get; set; }
    public bool? IsActive { get; set; }
}
