using BBG.RouteOpt.Application.Common;

namespace BBG.RouteOpt.Application.Optimizations;

/// <summary>
/// Sipariş rota optimizasyonunu mevcut algoritma motorlarıyla orkestre eden,
/// snapshot ile atomik olarak kaydeden ve geçmiş sonuçları sorgulayan servis sözleşmesi.
/// </summary>
public interface IOptimizationPersistenceService
{
    /// <summary>
    /// Ready durumundaki sipariş için Baseline, Nearest Neighbor ve NN + 2-opt algoritmalarını
    /// tek mesafe matrisi üzerinde çalıştırır, snapshot ile atomik transaction içinde kaydeder.
    /// Başarısız çalıştırmalarda veritabanına kısmi veya hatalı kayıt bırakmaz (K2-B).
    /// </summary>
    Task<ServiceResult<Guid>> ExecuteAndSaveAsync(
        ExecuteOptimizationRequestDto request,
        Guid? executedByUserId,
        string? executedByUserName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Filtrelenmiş geçmiş optimizasyon çalışmalarını döner.
    /// </summary>
    Task<IReadOnlyList<OptimizationRunListItemDto>> GetHistoryAsync(
        OptimizationRunFilterDto? filter = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Belirli bir optimizasyon çalışmasının dondurulmuş snapshot ve 3 algoritma detayını döner.
    /// </summary>
    Task<OptimizationRunDetailDto?> GetRunDetailAsync(
        Guid runId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Optimizasyon başlatılabilecek Ready durumundaki (en az 1 kalemli) siparişleri döner.
    /// </summary>
    Task<IReadOnlyList<OptimizableOrderLookupDto>> GetReadyOrdersAsync(
        Guid? warehouseId = null,
        CancellationToken cancellationToken = default);
}
