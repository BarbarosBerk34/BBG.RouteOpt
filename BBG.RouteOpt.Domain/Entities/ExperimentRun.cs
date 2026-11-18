using BBG.RouteOpt.Domain.Common;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Bir deney senaryosunun tekil bir tekrarını / çalıştırma iterasyonunu temsil eder.
/// Başarılı veya başarısız sonlanma durumlarını, girdi verisinin tam snapshot'ını ve algoritma sürümünü saklar.
/// </summary>
public class ExperimentRun : BaseEntity
{
    public Guid ExperimentScenarioId { get; set; }

    /// <summary>
    /// Senaryoya ait iterasyon / tekrar numarası (örn. 1..100).
    /// Her tekrarın sonucunun bağımsız analiz edilmesini sağlar.
    /// </summary>
    public int RunNumber { get; set; } = 1;

    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    public ExperimentRunStatus Status { get; set; } = ExperimentRunStatus.Pending;

    /// <summary>
    /// Toplam iterasyon yürütme süresi (milisaniye).
    /// </summary>
    public double ExecutionDurationMs { get; set; }

    /// <summary>
    /// Çalıştırma anındaki algoritma ve motor sürümü (izlenebilirlik).
    /// </summary>
    public string AlgorithmVersion { get; set; } = string.Empty;

    /// <summary>
    /// Bu tekrar için üretilen sentetik sipariş kümesi ve lokasyon koordinatlarının dondurulmuş JSON snapshot'ı.
    /// </summary>
    public string InputSnapshotJson { get; set; } = string.Empty;

    /// <summary>
    /// Başarısız çalıştırmalarda hata detayı.
    /// </summary>
    public string? ErrorMessage { get; set; }

    public Guid? ExecutedByUserId { get; set; }

    // Navigation properties
    public ExperimentScenario Scenario { get; set; } = null!;
    public ICollection<ExperimentResult> Results { get; set; } = new List<ExperimentResult>();
}
