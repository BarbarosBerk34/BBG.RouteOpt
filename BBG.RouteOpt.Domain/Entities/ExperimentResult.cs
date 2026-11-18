using BBG.RouteOpt.Domain.Common;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Bir deney çalıştırması (ExperimentRun) kapsamında tek bir algoritmanın elde ettiği performans sonucudur.
/// </summary>
public class ExperimentResult : BaseEntity
{
    public Guid ExperimentRunId { get; set; }
    public RoutingAlgorithmType AlgorithmType { get; set; }

    /// <summary>
    /// Algoritmanın ürettiği toplam rota uzunluğu (metre).
    /// </summary>
    public double TotalDistance { get; set; }

    /// <summary>
    /// Algoritma hesaplama süresi (milisaniye).
    /// </summary>
    public double ExecutionTimeMs { get; set; }

    /// <summary>
    /// Başlangıç sırasına göre rota kısalma / iyileşme oranı (%).
    /// </summary>
    public double? ImprovementPercentage { get; set; }

    /// <summary>
    /// Sıralı ziyaret dizisi (JSON formatında).
    /// </summary>
    public string VisitSequenceJson { get; set; } = string.Empty;

    /// <summary>
    /// Hücresel veya vektörel güzergâh koordinatları (JSON formatında).
    /// </summary>
    public string RoutePathJson { get; set; } = string.Empty;

    /// <summary>
    /// Akademik değerlendirme için ek metrikler (dönüş sayısı, koridor değişimleri vb.) JSON formatında.
    /// </summary>
    public string? MetricsJson { get; set; }

    // Navigation properties
    public ExperimentRun ExperimentRun { get; set; } = null!;
}
