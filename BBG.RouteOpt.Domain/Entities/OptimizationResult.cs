using BBG.RouteOpt.Domain.Common;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Belirli bir optimizasyon çalıştırmasında tek bir algoritmanın (Başlangıç Sırası, NN, NN+2-Opt) ürettiği rota sonucudur.
/// Toplam mesafe, hesaplama süresi, durak sırası ve yol güzergâh detaylarını saklar.
/// </summary>
public class OptimizationResult : BaseEntity
{
    public Guid OptimizationRunId { get; set; }
    public RoutingAlgorithmType AlgorithmType { get; set; }

    /// <summary>
    /// Algoritma tarafından hesaplanan toplam rota mesafesi (metre cinsinden).
    /// </summary>
    public double TotalDistance { get; set; }

    /// <summary>
    /// Algoritmanın hesaplama süresi (milisaniye cinsinden).
    /// </summary>
    public double ExecutionTimeMs { get; set; }

    /// <summary>
    /// Sıralı lokasyon/ürün ziyaret dizisi (JSON formatında ID ve sıra listesi).
    /// </summary>
    public string VisitSequenceJson { get; set; } = string.Empty;

    /// <summary>
    /// İki nokta arasındaki hücresel güzergâh, köşe koordinatları ve dönüş adımları (JSON formatında).
    /// </summary>
    public string RoutePathJson { get; set; } = string.Empty;

    public bool IsFeasible { get; set; } = true;

    /// <summary>
    /// Bu çalıştırmadaki algoritmalar arasında en iyi (en kısa) rota olup olmadığı.
    /// </summary>
    public bool IsBestResult { get; set; } = false;

    /// <summary>
    /// Başlangıç sipariş sırasına (Baseline) göre mesafe iyileşme yüzdesi.
    /// </summary>
    public double? ImprovementOverInitialPercentage { get; set; }

    // Navigation properties
    public OptimizationRun OptimizationRun { get; set; } = null!;
}
