using BBG.RouteOpt.Application.Routing;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.Optimizations;

public sealed class ExecuteOptimizationRequestDto
{
    public Guid WarehouseId { get; set; }
    public Guid OrderId { get; set; }
    public string? IdempotencyKey { get; set; }
}

public sealed class OptimizationRunFilterDto
{
    public Guid? WarehouseId { get; set; }
    public string? OrderNumber { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public OptimizationStatus? Status { get; set; }
}

public sealed class OptimizableOrderLookupDto
{
    public Guid OrderId { get; set; }
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public int Priority { get; set; }
    public DateTime OrderDate { get; set; }
    public int LineCount { get; set; }
    public int DistinctLocationCount { get; set; }
    public int TotalQuantity { get; set; }
    public string DisplayText => $"{OrderNumber} — {LineCount} Ürün / {DistinctLocationCount} Durak ({TotalQuantity} Adet)";
}

public sealed class OptimizationRunListItemDto
{
    public Guid Id { get; set; }
    public int RunNumber { get; set; }
    public Guid? OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public DateTime ExecutedAt { get; set; }
    public OptimizationStatus Status { get; set; }
    public RoutingAlgorithmType? BestAlgorithm { get; set; }
    public double? BestDistance { get; set; }
    public double? BaselineDistance { get; set; }
    public double? BestImprovementPercentage { get; set; }
    public string ExecutedByUserName { get; set; } = "-";
    public int UniqueStopCount { get; set; }
}

public sealed class OptimizationAlgorithmResultDto
{
    public Guid Id { get; set; }
    public RoutingAlgorithmType AlgorithmType { get; set; }
    public string AlgorithmDisplayName => AlgorithmType switch
    {
        RoutingAlgorithmType.InitialOrder => "Baseline (Başlangıç Sırası)",
        RoutingAlgorithmType.NearestNeighbor => "Nearest Neighbor (En Yakın Komşu)",
        RoutingAlgorithmType.NearestNeighbor2Opt => "NN + 2-opt (Yerel İyileştirme)",
        _ => AlgorithmType.ToString()
    };

    public double TotalDistance { get; set; }
    public double ExecutionTimeMs { get; set; }
    public bool IsFeasible { get; set; }
    public bool IsBestResult { get; set; }
    public double? ImprovementOverInitialPercentage { get; set; }
    public double? AdditionalImprovementOverNearestNeighborPercentage { get; set; }
    public int AcceptedImprovementCount { get; set; }
    public int CompletedScanCount { get; set; }
    public int EvaluatedCandidateCount { get; set; }
    public TwoOptTerminationReason TerminationReason { get; set; }
    public double? SelectionOrSearchTimeMs { get; set; }
    public double? FinalEvaluationTimeMs { get; set; }
    public double? CombinedWithNearestNeighborTimeMs { get; set; }

    public OptimizationVisitSequenceSnapshot VisitSequence { get; set; } = new();
    public OptimizationRoutePathSnapshot RoutePath { get; set; } = new();
}

public sealed class OptimizationRunDetailDto
{
    public Guid Id { get; set; }
    public int RunNumber { get; set; }
    public Guid? OrderId { get; set; }
    public Guid WarehouseId { get; set; }
    public DateTime ExecutedAt { get; set; }
    public OptimizationStatus Status { get; set; }
    public string AlgorithmVersion { get; set; } = string.Empty;
    public string ExecutedByUserName { get; set; } = "-";

    // Snapshot & parametreler
    public OptimizationInputSnapshot InputSnapshot { get; set; } = new();
    public OptimizationParametersSnapshot Parameters { get; set; } = new();
    public List<OptimizationAlgorithmResultDto> Results { get; set; } = new();

    // Güncel kayıtlarla karşılaştırma uyarıları
    public bool IsOrderModifiedSinceRun { get; set; }
    public OrderStatus? CurrentOrderStatus { get; set; }
    public bool IsWarehouseLayoutModifiedSinceRun { get; set; }

    // Özet KPI yardımcıları
    public OptimizationAlgorithmResultDto? BestResult => Results.FirstOrDefault(r => r.IsBestResult) ?? Results.FirstOrDefault(r => r.IsFeasible);
    public OptimizationAlgorithmResultDto? BaselineResult => Results.FirstOrDefault(r => r.AlgorithmType == RoutingAlgorithmType.InitialOrder);
    public double? DistanceSavedMeters =>
        BaselineResult is { IsFeasible: true } b && BestResult is { IsFeasible: true } best
            ? Math.Round(b.TotalDistance - best.TotalDistance, 4)
            : null;
}
