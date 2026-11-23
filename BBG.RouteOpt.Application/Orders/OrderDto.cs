using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.Orders;

/// <summary>
/// Sipariş kalemini (ürün, dondurulmuş lokasyon, miktar, sıra) temsil eden veri transfer nesnesi.
/// </summary>
public class OrderLineDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? ProductCategory { get; set; }

    public Guid PickingLocationId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public int CellRow { get; set; }
    public int CellColumn { get; set; }
    public string CellCoordinateText => $"({CellRow}, {CellColumn})";

    public int Quantity { get; set; } = 1;
    public int InitialSequence { get; set; }

    public double UnitWeight { get; set; }
    public double UnitVolume { get; set; }
    public double TotalWeight => Quantity * UnitWeight;
    public double TotalVolume => Quantity * UnitVolume;

    public bool IsPicked { get; set; }
    public DateTime? PickedAt { get; set; }
    public bool IsLocationVerified { get; set; } = true;
}

/// <summary>
/// Sipariş listeleme ve tablo gösterimi için veri transfer nesnesi.
/// </summary>
public class OrderDto
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;

    public string OrderNumber { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public string StatusName => GetStatusDisplayName(Status);
    public int Priority { get; set; } = 1;
    public string PriorityName => GetPriorityDisplayName(Priority);

    public DateTime OrderDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public int LineCount { get; set; }
    public int DistinctProductCount { get; set; }
    public int TotalQuantity { get; set; }
    public double TotalWeight { get; set; }
    public double TotalVolume { get; set; }
    public int DistinctLocationsCount { get; set; }
    public string LocationsSummary { get; set; } = string.Empty;

    public bool IsReadyForRouting => Status == OrderStatus.Ready && LineCount > 0;
    public bool CanEdit => Status == OrderStatus.Ready;
    public bool CanCancel => Status != OrderStatus.Completed && Status != OrderStatus.Cancelled;

    public static string GetStatusDisplayName(OrderStatus status) => status switch
    {
        OrderStatus.Ready => "Hazır",
        OrderStatus.InProgress => "Toplama Aşamasında",
        OrderStatus.Completed => "Tamamlandı",
        OrderStatus.Cancelled => "İptal Edildi",
        _ => status.ToString()
    };

    public static string GetPriorityDisplayName(int priority) => priority switch
    {
        1 => "Düşük",
        2 => "Normal",
        3 => "Yüksek",
        4 => "Acil",
        _ => $"Öncelik {priority}"
    };
}

/// <summary>
/// Sipariş detay sayfası ve önizleme paneli için zenginleştirilmiş veri transfer nesnesi.
/// </summary>
public class OrderDetailDto : OrderDto
{
    public string? Notes { get; set; }
    public DateTime? PickingStartedAt { get; set; }
    public DateTime? PickingCompletedAt { get; set; }
    public Guid? CompletedByUserId { get; set; }
    public string? CompletedByUserName { get; set; }

    public byte[]? RowVersion { get; set; }
    public string RowVersionBase64 => RowVersion != null ? Convert.ToBase64String(RowVersion) : string.Empty;

    public IReadOnlyList<OrderLineDto> Lines { get; set; } = Array.Empty<OrderLineDto>();
}

/// <summary>
/// Sipariş oluşturma ve düzenleme formlarında ürün seçimi için DTO.
/// </summary>
public class OrderProductLookupDto
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public double Weight { get; set; }
    public double Volume { get; set; }

    public Guid PickingLocationId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public int CellRow { get; set; }
    public int CellColumn { get; set; }
    public string CoordinateText => $"({CellRow}, {CellColumn})";
    public bool IsLocationActive { get; set; }

    public string DisplayText => $"{Sku} — {Name} ({LocationCode} / {CoordinateText}) [Ağır: {Weight:F2}kg]";
}
