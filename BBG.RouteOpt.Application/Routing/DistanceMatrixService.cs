using BBG.RouteOpt.Application.Graph;

namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// Tek kaynaklı Dijkstra sonuçlarını yeniden kullanarak cache'siz, deterministik
/// yaklaşım düğümü seviyesinde mesafe matrisi üreten servis implementasyonu.
/// </summary>
public sealed class DistanceMatrixService : IDistanceMatrixService
{
    private readonly IDijkstraShortestPathService _dijkstraService;

    public DistanceMatrixService(IDijkstraShortestPathService dijkstraService)
    {
        _dijkstraService = dijkstraService ?? throw new ArgumentNullException(nameof(dijkstraService));
    }

    public DistanceMatrix BuildForWarehouse(WarehouseGraph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        return BuildForPickingLocations(graph, graph.PickingLocationConnections.Keys);
    }

    public DistanceMatrix BuildForPickingLocations(WarehouseGraph graph, IEnumerable<Guid> pickingLocationIds)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(pickingLocationIds);

        var locationApproachMap = new Dictionary<Guid, IReadOnlyList<string>>();
        var requiredNodes = new HashSet<string>(StringComparer.Ordinal);

        foreach (var locationId in pickingLocationIds)
        {
            if (locationApproachMap.ContainsKey(locationId))
                continue;

            var validApproaches = graph.GetPickingLocationNeighbors(locationId)
                .Where(nodeId => graph.Nodes.ContainsKey(nodeId))
                .Distinct(StringComparer.Ordinal)
                .OrderBy(nodeId => nodeId, StringComparer.Ordinal)
                .ToList();

            locationApproachMap[locationId] = validApproaches.AsReadOnly();

            foreach (var approachNodeId in validApproaches)
            {
                requiredNodes.Add(approachNodeId);
            }
        }

        return BuildForNodes(graph, requiredNodes, locationApproachMap);
    }

    public DistanceMatrix BuildForNodes(
        WarehouseGraph graph,
        IEnumerable<string> keyNodeIds,
        IReadOnlyDictionary<Guid, IReadOnlyList<string>>? pickingLocationApproachNodes = null)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(keyNodeIds);

        if (string.IsNullOrWhiteSpace(graph.DepotNodeId) || !graph.Nodes.ContainsKey(graph.DepotNodeId))
            throw new InvalidOperationException("Mesafe matrisi oluşturulabilmesi için depo grafında geçerli bir Depot düğümü bulunmalıdır.");

        var depotNodeId = graph.DepotNodeId;

        // Kilit düğümleri tekilleştir; Depot her zaman indeks 0, diğerleri deterministik sıralı
        var uniqueOtherNodes = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var nodeId in keyNodeIds)
        {
            if (string.IsNullOrWhiteSpace(nodeId) || !graph.Nodes.ContainsKey(nodeId))
                throw new ArgumentException($"Mesafe matrisi için geçersiz graf düğümü: '{nodeId}'.", nameof(keyNodeIds));

            if (!string.Equals(nodeId, depotNodeId, StringComparison.Ordinal))
            {
                uniqueOtherNodes.Add(nodeId);
            }
        }

        var orderedNodes = new List<string>(uniqueOtherNodes.Count + 1) { depotNodeId };
        orderedNodes.AddRange(uniqueOtherNodes);

        var nodeCount = orderedNodes.Count;
        var nodeIndices = new Dictionary<string, int>(nodeCount, StringComparer.Ordinal);
        for (int i = 0; i < nodeCount; i++)
        {
            nodeIndices[orderedNodes[i]] = i;
        }

        var distances = new double[nodeCount, nodeCount];
        var trees = new Dictionary<string, SingleSourceShortestPathTree>(nodeCount, StringComparer.Ordinal);
        int dijkstraRuns = 0;

        for (int i = 0; i < nodeCount; i++)
        {
            var sourceId = orderedNodes[i];
            var tree = _dijkstraService.ComputeSingleSource(graph, sourceId);
            trees[sourceId] = tree;
            dijkstraRuns++;

            for (int j = 0; j < nodeCount; j++)
            {
                if (i == j)
                {
                    distances[i, j] = 0.0;
                }
                else
                {
                    distances[i, j] = tree.GetDistance(orderedNodes[j]);
                }
            }
        }

        var approachCopy = pickingLocationApproachNodes != null
            ? new Dictionary<Guid, IReadOnlyList<string>>(pickingLocationApproachNodes)
            : new Dictionary<Guid, IReadOnlyList<string>>();

        return new DistanceMatrix(
            graph,
            depotNodeId,
            orderedNodes.AsReadOnly(),
            nodeIndices,
            distances,
            trees,
            approachCopy,
            dijkstraRuns);
    }
}
