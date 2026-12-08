using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// Sipariş kaleminden gelen toplama noktası ve başlangıç sıra numarasını temsil eder.
/// </summary>
public sealed record OrderStopInput(Guid PickingLocationId, int InitialSequence);

/// <summary>
/// Rota optimizasyon servisine iletilen sipariş bazlı girdi modeli.
/// </summary>
public sealed record RouteOptimizationRequest(
    Guid OrderId,
    Guid WarehouseId,
    IReadOnlyList<OrderStopInput> Stops)
{
    /// <summary>
    /// Sıralı toplama noktası kimliklerinden 1..N InitialSequence atayarak istek üretir.
    /// </summary>
    public static RouteOptimizationRequest FromOrderedLocations(
        Guid orderId,
        Guid warehouseId,
        IEnumerable<Guid> orderedPickingLocationIds)
    {
        ArgumentNullException.ThrowIfNull(orderedPickingLocationIds);
        var stops = orderedPickingLocationIds
            .Select((locId, index) => new OrderStopInput(locId, index + 1))
            .ToList();

        return new RouteOptimizationRequest(orderId, warehouseId, stops.AsReadOnly());
    }
}

/// <summary>
/// 2-opt yerel arama algoritması için yapılandırma parametreleri.
/// </summary>
public sealed record TwoOptOptions(
    double ImprovementEpsilon = 1e-6,
    int MaxIterations = 1000)
{
    public static TwoOptOptions Default { get; } = new();

    public void Validate()
    {
        if (ImprovementEpsilon < 0 || double.IsNaN(ImprovementEpsilon) || double.IsInfinity(ImprovementEpsilon))
            throw new ArgumentOutOfRangeException(nameof(ImprovementEpsilon), "İyileştirme toleransı negatif olmayan sonlu bir sayı olmalıdır.");

        if (MaxIterations < 0)
            throw new ArgumentOutOfRangeException(nameof(MaxIterations), "Maksimum iterasyon sınırı negatif olamaz.");
    }
}

/// <summary>
/// 2-opt algoritmasının sonlanma nedenini açıkça belirtir.
/// </summary>
public enum TwoOptTerminationReason
{
    None = 0,
    NoImprovementFound = 1,
    MaxIterationsReached = 2,
    InsufficientStops = 3,
    InfeasibleInitialRoute = 4
}

/// <summary>
/// Tek bir rota algoritmasının (Baseline, Nearest Neighbor veya NN + 2-opt) ortak sonuç modeli.
/// </summary>
public sealed record RouteOptimizationResult(
    RoutingAlgorithmType AlgorithmType,
    Guid OrderId,
    Guid WarehouseId,
    bool IsFeasible,
    string? ErrorMessage,
    IReadOnlyList<Guid> InitialStopOrder,
    IReadOnlyList<Guid> ResultStopOrder,
    RouteEvaluationResult? Evaluation,
    double TotalDistance,
    double ExecutionTimeMs,
    int IterationCount,
    int EvaluatedCandidateCount,
    double? ImprovementOverBaselinePercentage,
    // NN & 2-opt ayrıntılı analiz alanları
    IReadOnlyList<string>? GreedySelectedApproachNodes = null,
    double? InitialNearestNeighborDistance = null,
    double? AdditionalImprovementOverNearestNeighborPercentage = null,
    TwoOptTerminationReason TerminationReason = TwoOptTerminationReason.None,
    int AcceptedImprovementCount = 0,
    int CompletedScanCount = 0,
    double? SelectionOrSearchTimeMs = null,
    double? FinalEvaluationTimeMs = null)
{
    public static RouteOptimizationResult Infeasible(
        RoutingAlgorithmType algorithmType,
        Guid orderId,
        Guid warehouseId,
        IReadOnlyList<Guid> initialStopOrder,
        string errorMessage,
        double executionTimeMs = 0.0,
        TwoOptTerminationReason terminationReason = TwoOptTerminationReason.None) =>
        new(
            AlgorithmType: algorithmType,
            OrderId: orderId,
            WarehouseId: warehouseId,
            IsFeasible: false,
            ErrorMessage: errorMessage,
            InitialStopOrder: initialStopOrder,
            ResultStopOrder: Array.Empty<Guid>(),
            Evaluation: null,
            TotalDistance: double.PositiveInfinity,
            ExecutionTimeMs: executionTimeMs,
            IterationCount: 0,
            EvaluatedCandidateCount: 0,
            ImprovementOverBaselinePercentage: null,
            TerminationReason: terminationReason);
}

/// <summary>
/// Aynı graf ve mesafe matrisi üzerinde Baseline, Nearest Neighbor ve NN + 2-opt
/// algoritmalarının karşılaştırmalı çalıştırma sonucunu temsil eder.
/// </summary>
public sealed record OrderOptimizationComparisonResult(
    Guid OrderId,
    Guid WarehouseId,
    int UniqueStopCount,
    int DistanceMatrixSize,
    int DijkstraExecutionCount,
    double MatrixBuildTimeMs,
    RouteOptimizationResult Baseline,
    RouteOptimizationResult NearestNeighbor,
    RouteOptimizationResult NearestNeighbor2Opt,
    RoutingAlgorithmType? BestAlgorithm,
    double? BestDistance,
    double TotalCompareTimeMs);
