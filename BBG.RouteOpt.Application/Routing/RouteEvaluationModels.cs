namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// Rota üzerindeki tekil bir toplama durağını ve DP tarafından seçilen yaklaşım düğümünü temsil eder.
/// </summary>
public sealed record EvaluatedRouteStop(
    int VisitOrder,
    Guid PickingLocationId,
    string SelectedApproachNodeId,
    double CumulativeDistance);

/// <summary>
/// İki ardışık durak (veya Depot bağlantısı) arasındaki fiziksel yürüyüş parçasını temsil eder.
/// </summary>
public sealed record RouteLeg(
    int LegIndex,
    string FromLabel,
    string ToLabel,
    ShortestPathResult Path);

/// <summary>
/// Sabit bir toplama noktası ziyaret sırası için DP tabanlı sürekli rota değerlendirme sonucunu temsil eder.
/// </summary>
public sealed record RouteEvaluationResult(
    bool IsFeasible,
    string? ErrorMessage,
    string DepotNodeId,
    double TotalDistance,
    IReadOnlyList<EvaluatedRouteStop> Stops,
    IReadOnlyList<RouteLeg> Legs,
    IReadOnlyList<string> WalkedNodeIds,
    IReadOnlyList<PathStep> WalkedSteps)
{
    public static RouteEvaluationResult Infeasible(string depotNodeId, string errorMessage) =>
        new(
            IsFeasible: false,
            ErrorMessage: errorMessage,
            DepotNodeId: depotNodeId,
            TotalDistance: double.PositiveInfinity,
            Stops: Array.Empty<EvaluatedRouteStop>(),
            Legs: Array.Empty<RouteLeg>(),
            WalkedNodeIds: Array.Empty<string>(),
            WalkedSteps: Array.Empty<PathStep>());
}
