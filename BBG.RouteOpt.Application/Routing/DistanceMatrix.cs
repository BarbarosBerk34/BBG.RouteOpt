using BBG.RouteOpt.Application.Graph;

namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// Depot ve toplama noktalarının benzersiz yaklaşım düğümleri arasındaki
/// en kısa yol mesafelerini ve yol ağaçlarını tutan, istek bazlı (cache'siz) mesafe matrisi.
/// </summary>
public sealed class DistanceMatrix
{
    private readonly WarehouseGraph _graph;
    private readonly Dictionary<string, int> _nodeIndices;
    private readonly double[,] _distances;
    private readonly Dictionary<string, SingleSourceShortestPathTree> _shortestPathTrees;
    private readonly Dictionary<Guid, IReadOnlyList<string>> _pickingLocationApproachNodes;

    public Guid WarehouseId => _graph.WarehouseId;
    public string DepotNodeId { get; }
    public IReadOnlyList<string> NodeIds { get; }
    public int Size => NodeIds.Count;
    public int DijkstraExecutionCount { get; }
    public IReadOnlyDictionary<Guid, IReadOnlyList<string>> PickingLocationApproachNodes => _pickingLocationApproachNodes;

    public DistanceMatrix(
        WarehouseGraph graph,
        string depotNodeId,
        IReadOnlyList<string> nodeIds,
        Dictionary<string, int> nodeIndices,
        double[,] distances,
        Dictionary<string, SingleSourceShortestPathTree> shortestPathTrees,
        Dictionary<Guid, IReadOnlyList<string>> pickingLocationApproachNodes,
        int dijkstraExecutionCount)
    {
        _graph = graph ?? throw new ArgumentNullException(nameof(graph));
        DepotNodeId = depotNodeId ?? throw new ArgumentNullException(nameof(depotNodeId));
        NodeIds = nodeIds ?? throw new ArgumentNullException(nameof(nodeIds));
        _nodeIndices = nodeIndices ?? throw new ArgumentNullException(nameof(nodeIndices));
        _distances = distances ?? throw new ArgumentNullException(nameof(distances));
        _shortestPathTrees = shortestPathTrees ?? throw new ArgumentNullException(nameof(shortestPathTrees));
        _pickingLocationApproachNodes = pickingLocationApproachNodes ?? throw new ArgumentNullException(nameof(pickingLocationApproachNodes));
        DijkstraExecutionCount = dijkstraExecutionCount;
    }

    /// <summary>
    /// Belirtilen graf düğümünün mesafe matrisi kapsamında olup olmadığını döner.
    /// </summary>
    public bool ContainsNode(string nodeId) =>
        !string.IsNullOrWhiteSpace(nodeId) && _nodeIndices.ContainsKey(nodeId);

    /// <summary>
    /// Matris kapsamındaki iki düğüm arasındaki en kısa yol maliyetini O(1) sürede döner.
    /// Hedef erişilemiyorsa +∞ döner.
    /// </summary>
    public double GetDistance(string fromNodeId, string toNodeId)
    {
        var fromIndex = GetNodeIndex(fromNodeId, nameof(fromNodeId));
        var toIndex = GetNodeIndex(toNodeId, nameof(toNodeId));
        return _distances[fromIndex, toIndex];
    }

    /// <summary>
    /// Matris kapsamındaki iki düğüm arasında erişilebilir bir yol olup olmadığını döner.
    /// </summary>
    public bool IsReachable(string fromNodeId, string toNodeId) =>
        !double.IsPositiveInfinity(GetDistance(fromNodeId, toNodeId));

    /// <summary>
    /// Tek kaynaklı Dijkstra ağacını yeniden kullanarak iki düğüm arasındaki gerçek yürüyüş yolunu üretir.
    /// </summary>
    public ShortestPathResult GetPath(string fromNodeId, string toNodeId)
    {
        _ = GetNodeIndex(fromNodeId, nameof(fromNodeId));
        _ = GetNodeIndex(toNodeId, nameof(toNodeId));

        if (string.Equals(fromNodeId, toNodeId, StringComparison.Ordinal))
            return ShortestPathResult.ZeroLength(fromNodeId);

        var tree = _shortestPathTrees[fromNodeId];
        return tree.ReconstructPath(toNodeId, _graph);
    }

    /// <summary>
    /// Bir toplama noktasına ait geçerli ve deterministik sıralı yaklaşım düğümlerini döner.
    /// </summary>
    public IReadOnlyList<string> GetApproachNodes(Guid pickingLocationId)
    {
        if (_pickingLocationApproachNodes.TryGetValue(pickingLocationId, out var nodes))
            return nodes;

        return Array.Empty<string>();
    }

    private int GetNodeIndex(string nodeId, string paramName)
    {
        if (string.IsNullOrWhiteSpace(nodeId) || !_nodeIndices.TryGetValue(nodeId, out var index))
            throw new ArgumentException($"Düğüm '{nodeId}' bu mesafe matrisi kapsamında yer almamaktadır.", paramName);

        return index;
    }
}
