using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.PickingLocations;

/// <summary>
/// Yeni toplama noktası oluşturma komut/girdi modeli.
/// </summary>
public class CreatePickingLocationDto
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
}

/// <summary>
/// Toplama noktası güncelleme komut/girdi modeli.
/// </summary>
public class UpdatePickingLocationDto
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid WarehouseCellId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? Shelf { get; set; }
    public string? Position { get; set; }
    public LocationSide Side { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Ürün ekleme ve düzenleme formlarında toplama noktası seçimi için özet DTO.
/// </summary>
public class PickingLocationLookupDto
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public string CellCoordinateText { get; set; } = string.Empty;
    public string CoordinateText => CellCoordinateText;
    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? Shelf { get; set; }
    public LocationSide Side { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }

    public string DisplayText => $"{LocationCode} — {CellCoordinateText} (Raf: {Rack ?? "-"}, Kat: {Shelf ?? "-"}) [{ProductCount} Ürün]";
}

/// <summary>
/// Toplama noktası oluşturma formunda deponun atanabilir StorageRack hücrelerini listeleyen DTO.
/// </summary>
public class EligibleRackCellDto
{
    public Guid CellId { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
    public string CoordinateText => $"({Row}, {Column})";
    public int? AisleNumber { get; set; }
    public int ExistingLocationCount { get; set; }
    public bool IsAccessibleFromDepot { get; set; }

    public string DisplayText => $"Satır {Row}, Sütun {Column} {(AisleNumber.HasValue ? $"- Koridor {AisleNumber}" : "")} [{ExistingLocationCount} Nokta Tanımlı]";
}
