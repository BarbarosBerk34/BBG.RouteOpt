using BBG.RouteOpt.Application.Routing;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.Optimizations;

/// <summary>
/// OptimizationRun.InputSnapshotJson için versiyonlanabilir dondurulmuş girdi sözleşmesi.
/// Değişken OrderLineId değerlerine bağımlı değildir; depo yerleşimi sonradan değişse bile
/// geçmiş rotanın birebir görüntülenmesini garanti eder.
/// </summary>
public sealed class OptimizationInputSnapshot
{
    public string SchemaVersion { get; set; } = "1.0";

    // Sipariş bilgileri
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string OrderRowVersionBase64 { get; set; } = string.Empty;
    public OrderStatus OrderStatusAtRun { get; set; }
    public int OrderPriority { get; set; }

    // Depo ve yerleşim bilgileri
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    public double Width { get; set; }
    public double Length { get; set; }
    public double CellWidth { get; set; }
    public double CellHeight { get; set; }
    public string DepotNodeId { get; set; } = string.Empty;

    public List<SnapshotGridCell> GridCells { get; set; } = new();
    public List<SnapshotOrderItem> OrderItems { get; set; } = new();
}

public sealed class SnapshotGridCell
{
    public int Row { get; set; }
    public int Column { get; set; }
    public WarehouseCellType CellType { get; set; }
    public bool IsAccessible { get; set; }
    public string? NodeId { get; set; }
}

public sealed class SnapshotOrderItem
{
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public Guid PickingLocationId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public int CellRow { get; set; }
    public int CellColumn { get; set; }
    public int InitialSequence { get; set; }
}

/// <summary>
/// OptimizationRun.ParametersJson için algoritma parametreleri ve ortak hazırlık süreleri sözleşmesi.
/// </summary>
public sealed class OptimizationParametersSnapshot
{
    public string SchemaVersion { get; set; } = "1.0";
    public string AlgorithmVersion { get; set; } = "Task06-v1.0";
    public string NearestNeighborStrategy { get; set; } = "AlternativeB-PhysicalNode";
    public string TwoOptStrategy { get; set; } = "BestImprovement-LayeredDP";
    public double ImprovementEpsilon { get; set; } = 1e-6;
    public int MaxIterations { get; set; } = 1000;
    public double GraphBuildTimeMs { get; set; }
    public double MatrixBuildTimeMs { get; set; }
    public int MatrixSize { get; set; }
    public int DijkstraExecutionCount { get; set; }
    public int UniqueStopCount { get; set; }
    public string? IdempotencyKey { get; set; }
}

/// <summary>
/// OptimizationResult.VisitSequenceJson için ziyaret sırası, durak ürünleri ve 2-opt sayaç sözleşmesi.
/// </summary>
public sealed class OptimizationVisitSequenceSnapshot
{
    public string SchemaVersion { get; set; } = "1.0";
    public List<SnapshotVisitStop> Stops { get; set; } = new();
    public double? AdditionalImprovementOverNearestNeighborPercentage { get; set; }
    public int AcceptedImprovementCount { get; set; }
    public int CompletedScanCount { get; set; }
    public int EvaluatedCandidateCount { get; set; }
    public TwoOptTerminationReason TerminationReason { get; set; }
    public double? SelectionOrSearchTimeMs { get; set; }
    public double? FinalEvaluationTimeMs { get; set; }
    public double? CombinedWithNearestNeighborTimeMs { get; set; }
}

public sealed class SnapshotVisitStop
{
    public int VisitOrder { get; set; }
    public Guid PickingLocationId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public int RackRow { get; set; }
    public int RackColumn { get; set; }
    public string SelectedApproachNodeId { get; set; } = string.Empty;
    public int ApproachRow { get; set; }
    public int ApproachColumn { get; set; }
    public double CumulativeDistance { get; set; }
    public List<SnapshotStopProduct> Products { get; set; } = new();
}

public sealed class SnapshotStopProduct
{
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int InitialSequence { get; set; }
}

/// <summary>
/// OptimizationResult.RoutePathJson için gerçek yürüyüş yolu ve düğüm koordinatları sözleşmesi.
/// </summary>
public sealed class OptimizationRoutePathSnapshot
{
    public string SchemaVersion { get; set; } = "1.0";
    public string DepotNodeId { get; set; } = string.Empty;
    public List<string> WalkedNodeIds { get; set; } = new();
    public List<SnapshotPathStep> WalkedSteps { get; set; } = new();
    public List<SnapshotRouteLeg> Legs { get; set; } = new();
    public List<SnapshotNodeCoord> NodeCoordinates { get; set; } = new();
}

public sealed class SnapshotPathStep
{
    public int StepIndex { get; set; }
    public string FromNodeId { get; set; } = string.Empty;
    public string ToNodeId { get; set; } = string.Empty;
    public double Weight { get; set; }
}

public sealed class SnapshotRouteLeg
{
    public int LegIndex { get; set; }
    public string FromLabel { get; set; } = string.Empty;
    public string ToLabel { get; set; } = string.Empty;
    public string SourceNodeId { get; set; } = string.Empty;
    public string TargetNodeId { get; set; } = string.Empty;
    public double Distance { get; set; }
    public int StepCount { get; set; }
}

public sealed class SnapshotNodeCoord
{
    public string NodeId { get; set; } = string.Empty;
    public int Row { get; set; }
    public int Column { get; set; }
}
