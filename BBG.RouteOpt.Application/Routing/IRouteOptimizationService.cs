using BBG.RouteOpt.Application.Graph;

namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// Baseline (InitialOrder), Nearest Neighbor (Alternatif B) ve Best Improvement 2-opt
/// rota optimizasyon algoritmalarını ortak mesafe matrisi ve DP değerlendiricisi üzerinde çalıştıran sözleşme.
/// </summary>
public interface IRouteOptimizationService
{
    /// <summary>
    /// Siparişin mevcut InitialSequence sırasını değiştirmeden DP sürekli değerlendiricisiyle referans rotayı hesaplar.
    /// </summary>
    RouteOptimizationResult EvaluateBaseline(
        WarehouseGraph graph,
        DistanceMatrix distanceMatrix,
        RouteOptimizationRequest request);

    /// <summary>
    /// Mevcut fiziksel yaklaşım düğümü üzerinden Nearest Neighbor (Alternatif B) ile ziyaret sırası üretir
    /// ve nihai rotayı DP değerlendiricisiyle oluşturur.
    /// </summary>
    RouteOptimizationResult RunNearestNeighbor(
        WarehouseGraph graph,
        DistanceMatrix distanceMatrix,
        RouteOptimizationRequest request,
        double? baselineDistance = null);

    /// <summary>
    /// Nearest Neighbor başlangıç sırası (veya verilen özel başlangıç sırası) üzerinden
    /// Best Improvement 2-opt yerel aramasını çalıştırır ve nihai rotayı DP ile oluşturur.
    /// </summary>
    RouteOptimizationResult RunTwoOpt(
        WarehouseGraph graph,
        DistanceMatrix distanceMatrix,
        RouteOptimizationRequest request,
        TwoOptOptions? options = null,
        IReadOnlyList<Guid>? customInitialOrder = null,
        double? baselineDistance = null,
        double? initialNearestNeighborDistance = null);

    /// <summary>
    /// Hazır depo grafı üzerinde mesafe matrisini yalnızca 1 kez oluşturup Baseline, Nearest Neighbor
    /// ve NN + 2-opt algoritmalarını aynı matris üzerinde karşılaştırmalı olarak çalıştırır.
    /// </summary>
    OrderOptimizationComparisonResult CompareAll(
        WarehouseGraph graph,
        RouteOptimizationRequest request,
        TwoOptOptions? twoOptOptions = null);
}
