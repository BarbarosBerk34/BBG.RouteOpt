using BBG.RouteOpt.Domain.Common;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Belirli bir sipariş veya lokasyon kümesi için rota optimizasyon çalıştırmasını temsil eder.
/// Girdi snapshot'ı, kullanılan algoritma sürümü ve çoklu algoritma sonuçlarını barındırır.
/// </summary>
public class OptimizationRun : BaseEntity
{
    public Guid? OrderId { get; set; }
    public Guid WarehouseId { get; set; }

    /// <summary>
    /// Sipariş veya senaryo için çalıştırma iterasyon numarası.
    /// Aynı sipariş üzerinde tekrar optimizasyon çalıştırılmasını destekler.
    /// </summary>
    public int RunNumber { get; set; } = 1;

    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    public OptimizationStatus Status { get; set; } = OptimizationStatus.Pending;

    /// <summary>
    /// Çalıştırılan optimizasyon motorunun / algoritma paketinin sürüm bilgisi (izlenebilirlik).
    /// </summary>
    public string AlgorithmVersion { get; set; } = string.Empty;

    /// <summary>
    /// Optimizasyon anındaki girdi parametreleri, koordinatlar ve sipariş kalemlerinin dondurulmuş JSON snapshot'ı.
    /// </summary>
    public string InputSnapshotJson { get; set; } = string.Empty;

    /// <summary>
    /// Çalıştırma anında uygulanan ek parametreler (örn. 2-opt maks iterasyon, başlangıç deposu koordinatı).
    /// </summary>
    public string? ParametersJson { get; set; }

    public string? ErrorMessage { get; set; }
    public Guid? ExecutedByUserId { get; set; }

    // Navigation properties
    public Order? Order { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    public ICollection<OptimizationResult> Results { get; set; } = new List<OptimizationResult>();
}
