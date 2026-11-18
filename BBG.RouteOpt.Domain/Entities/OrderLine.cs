using BBG.RouteOpt.Domain.Common;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Sipariş içerisindeki ürün kalemini ve atanmış toplama lokasyonunu temsil eder.
/// InitialSequence alanı siparişin orijinal geliş sırasını (baseline) korumak için kısıtlanmıştır.
/// </summary>
public class OrderLine : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public Guid PickingLocationId { get; set; }

    public int Quantity { get; set; } = 1;

    /// <summary>
    /// Sipariş içerisindeki başlangıç satır sırası (1, 2, 3...).
    /// Algoritma kıyaslamasında 'Başlangıç sipariş sırası' (Initial Order) rotası bu alan üzerinden türetilir.
    /// </summary>
    public int InitialSequence { get; set; }

    public bool IsPicked { get; set; } = false;
    public DateTime? PickedAt { get; set; }

    // Navigation properties
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public PickingLocation PickingLocation { get; set; } = null!;
}
