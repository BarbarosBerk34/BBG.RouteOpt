using BBG.RouteOpt.Application.Graph;

namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// En kısa yol üzerindeki yönlü tekil graf kenarı adımını temsil eder.
/// </summary>
public sealed record PathStep(string FromNodeId, string ToNodeId, double Weight);

/// <summary>
/// İki graf düğümü arasındaki en kısa yol hesaplama sonucunu temsil eder.
/// </summary>
public sealed record ShortestPathResult(
    string SourceNodeId,
    string TargetNodeId,
    bool IsReachable,
    double TotalDistance,
    IReadOnlyList<string> NodeIds,
    IReadOnlyList<PathStep> Steps)
{
    /// <summary>
    /// Hedef düğüme ulaşılamadığı durumlar için kontrollü sonuç üretir.
    /// </summary>
    public static ShortestPathResult Unreachable(string sourceNodeId, string targetNodeId) =>
        new(
            sourceNodeId,
            targetNodeId,
            IsReachable: false,
            TotalDistance: double.PositiveInfinity,
            NodeIds: Array.Empty<string>(),
            Steps: Array.Empty<PathStep>());

    /// <summary>
    /// Başlangıç ve hedef düğümün aynı olduğu durum için sıfır maliyetli yol üretir.
    /// </summary>
    public static ShortestPathResult ZeroLength(string nodeId) =>
        new(
            nodeId,
            nodeId,
            IsReachable: true,
            TotalDistance: 0.0,
            NodeIds: new[] { nodeId },
            Steps: Array.Empty<PathStep>());
}

/// <summary>
/// Tek kaynaklı Dijkstra çalıştırmasının tüm hedefler için yeniden kullanılabilir en kısa yol ağacı.
/// </summary>
public sealed class SingleSourceShortestPathTree
{
    private readonly Dictionary<string, double> _distances;
    private readonly Dictionary<string, string> _previousNodes;

    public string SourceNodeId { get; }
    public IReadOnlyDictionary<string, double> Distances => _distances;
    public IReadOnlyDictionary<string, string> PreviousNodes => _previousNodes;

    public SingleSourceShortestPathTree(
        string sourceNodeId,
        Dictionary<string, double> distances,
        Dictionary<string, string> previousNodes)
    {
        if (string.IsNullOrWhiteSpace(sourceNodeId))
            throw new ArgumentException("Kaynak düğüm kimliği boş olamaz.", nameof(sourceNodeId));

        SourceNodeId = sourceNodeId;
        _distances = distances ?? throw new ArgumentNullException(nameof(distances));
        _previousNodes = previousNodes ?? throw new ArgumentNullException(nameof(previousNodes));
    }

    /// <summary>
    /// Hedef düğüme kaynak düğümden erişilip erişilemediğini döner.
    /// </summary>
    public bool IsReachable(string targetNodeId) =>
        !string.IsNullOrWhiteSpace(targetNodeId)
        && _distances.TryGetValue(targetNodeId, out var distance)
        && !double.IsPositiveInfinity(distance);

    /// <summary>
    /// Hedef düğüme olan en kısa yol maliyetini döner; erişilemiyorsa +∞ döner.
    /// </summary>
    public double GetDistance(string targetNodeId) =>
        !string.IsNullOrWhiteSpace(targetNodeId) && _distances.TryGetValue(targetNodeId, out var distance)
            ? distance
            : double.PositiveInfinity;

    /// <summary>
    /// Önceki düğüm (previous) haritası üzerinden hedef düğüme giden en kısa yolu yeniden oluşturur.
    /// </summary>
    public ShortestPathResult ReconstructPath(string targetNodeId, WarehouseGraph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        if (string.IsNullOrWhiteSpace(targetNodeId) || !graph.Nodes.ContainsKey(targetNodeId))
            throw new ArgumentException($"Hedef düğüm '{targetNodeId}' graf içerisinde bulunmamaktadır.", nameof(targetNodeId));

        if (string.Equals(SourceNodeId, targetNodeId, StringComparison.Ordinal))
            return ShortestPathResult.ZeroLength(SourceNodeId);

        if (!IsReachable(targetNodeId))
            return ShortestPathResult.Unreachable(SourceNodeId, targetNodeId);

        var orderedNodes = new List<string>();
        var current = targetNodeId;
        var visitedGuard = new HashSet<string>(StringComparer.Ordinal);

        while (true)
        {
            if (!visitedGuard.Add(current))
                throw new InvalidOperationException($"Yol yeniden oluşturma sırasında beklenmeyen döngü tespit edildi: '{current}'.");

            orderedNodes.Add(current);

            if (string.Equals(current, SourceNodeId, StringComparison.Ordinal))
                break;

            if (!_previousNodes.TryGetValue(current, out var prev))
                return ShortestPathResult.Unreachable(SourceNodeId, targetNodeId);

            current = prev;
        }

        orderedNodes.Reverse();

        var steps = new List<PathStep>(orderedNodes.Count - 1);
        double edgeSum = 0.0;

        for (int i = 0; i < orderedNodes.Count - 1; i++)
        {
            var from = orderedNodes[i];
            var to = orderedNodes[i + 1];

            double? edgeWeight = null;
            foreach (var neighbor in graph.GetNeighbors(from))
            {
                if (string.Equals(neighbor.NeighborId, to, StringComparison.Ordinal))
                {
                    edgeWeight = neighbor.Weight;
                    break;
                }
            }

            if (!edgeWeight.HasValue)
                throw new InvalidOperationException($"Yol yeniden oluşturma hatası: '{from}' -> '{to}' kenarı grafta bulunamadı.");

            steps.Add(new PathStep(from, to, edgeWeight.Value));
            edgeSum += edgeWeight.Value;
        }

        return new ShortestPathResult(
            SourceNodeId,
            targetNodeId,
            IsReachable: true,
            TotalDistance: Math.Round(edgeSum, 4),
            NodeIds: orderedNodes.AsReadOnly(),
            Steps: steps.AsReadOnly());
    }
}
