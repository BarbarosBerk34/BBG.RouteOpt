using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.Orders;

/// <summary>
/// Yeni sipariş oluştururken eklenecek ürün kalemi girdi modeli.
/// </summary>
public class CreateOrderLineDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; } = 1;
    public int InitialSequence { get; set; }
}

/// <summary>
/// Yeni sipariş oluşturma komut/girdi modeli.
/// </summary>
public class CreateOrderDto
{
    public Guid WarehouseId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int Priority { get; set; } = 2; // Varsayılan: Normal
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    public List<CreateOrderLineDto> Lines { get; set; } = new();
}

/// <summary>
/// Sipariş güncelleme işleminde ürün kalemi girdi modeli.
/// </summary>
public class UpdateOrderLineDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; } = 1;
    public int InitialSequence { get; set; }
}

/// <summary>
/// Sipariş bilgileri ve kalemlerini güncelleme komut modeli.
/// </summary>
public class UpdateOrderDto
{
    public Guid Id { get; set; }
    public int Priority { get; set; } = 2;
    public DateTime OrderDate { get; set; }
    public string? Notes { get; set; }

    /// <summary>
    /// Eşzamanlılık (concurrency) kontrolü için satır sürümü.
    /// </summary>
    public byte[]? RowVersion { get; set; }

    public List<UpdateOrderLineDto> Lines { get; set; } = new();
}

/// <summary>
/// Sipariş listesi filtreleme parametreleri.
/// </summary>
public class OrderFilterDto
{
    public Guid? WarehouseId { get; set; }
    public OrderStatus? Status { get; set; }
    public int? Priority { get; set; }
    public string? SearchTerm { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
