using BBG.RouteOpt.Application.Graph;

namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// .NET yerleşik PriorityQueue veri yapısını kullanan, deterministik, durumsuz (stateless)
/// Dijkstra en kısa yol algoritması implementasyonu.
/// </summary>
public sealed class DijkstraShortestPathService : IDijkstraShortestPathService
{
    private const double Epsilon = 1e-9;

    private static readonly IComparer<(double Distance, string NodeId)> PriorityComparer =
        Comparer<(double Distance, string NodeId)>.Create(ComparePriority);

    public SingleSourceShortestPathTree ComputeSingleSource(WarehouseGraph graph, string sourceNodeId)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ValidateNodeExists(graph, sourceNodeId, nameof(sourceNodeId), "Başlangıç");

        return RunDijkstra(graph, sourceNodeId, targetNodeId: null);
    }

    public ShortestPathResult FindShortestPath(WarehouseGraph graph, string sourceNodeId, string targetNodeId)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ValidateNodeExists(graph, sourceNodeId, nameof(sourceNodeId), "Başlangıç");
        ValidateNodeExists(graph, targetNodeId, nameof(targetNodeId), "Hedef");

        if (string.Equals(sourceNodeId, targetNodeId, StringComparison.Ordinal))
            return ShortestPathResult.ZeroLength(sourceNodeId);

        var tree = RunDijkstra(graph, sourceNodeId, targetNodeId);
        return tree.ReconstructPath(targetNodeId, graph);
    }

    private static SingleSourceShortestPathTree RunDijkstra(
        WarehouseGraph graph,
        string sourceNodeId,
        string? targetNodeId)
    {
        var distances = new Dictionary<string, double>(graph.Nodes.Count, StringComparer.Ordinal);
        var previousNodes = new Dictionary<string, string>(graph.Nodes.Count, StringComparer.Ordinal);

        foreach (var nodeId in graph.Nodes.Keys)
        {
            distances[nodeId] = double.PositiveInfinity;
        }

        distances[sourceNodeId] = 0.0;

        var priorityQueue = new PriorityQueue<string, (double Distance, string NodeId)>(PriorityComparer);
        priorityQueue.Enqueue(sourceNodeId, (0.0, sourceNodeId));

        while (priorityQueue.TryDequeue(out var currentNodeId, out var currentPriority))
        {
            var knownDistance = distances[currentNodeId];

            // Stale queue entry kontrolü (Decrease-Key yerine lazy deletion)
            if (currentPriority.Distance > knownDistance + Epsilon)
                continue;

            // Tekil hedef sorgusunda erken sonlandırma (tüm kenarlar pozitifken deterministik ve kesin)
            if (targetNodeId != null && string.Equals(currentNodeId, targetNodeId, StringComparison.Ordinal))
                break;

            foreach (var neighbor in graph.GetNeighbors(currentNodeId))
            {
                if (neighbor.Weight < 0 || double.IsNaN(neighbor.Weight) || double.IsInfinity(neighbor.Weight))
                {
                    throw new InvalidOperationException(
                        $"Dijkstra algoritması negatif veya geçersiz kenar ağırlığı ile çalıştırılamaz: '{currentNodeId}' -> '{neighbor.NeighborId}' (Weight={neighbor.Weight}).");
                }

                if (!distances.TryGetValue(neighbor.NeighborId, out var neighborDistance))
                    continue;

                var candidateDistance = knownDistance + neighbor.Weight;

                if (candidateDistance < neighborDistance - Epsilon)
                {
                    distances[neighbor.NeighborId] = candidateDistance;
                    previousNodes[neighbor.NeighborId] = currentNodeId;
                    priorityQueue.Enqueue(neighbor.NeighborId, (candidateDistance, neighbor.NeighborId));
                }
                else if (Math.Abs(candidateDistance - neighborDistance) <= Epsilon)
                {
                    // Eşit maliyetli alternatif yollarda deterministik önceki düğüm seçimi (leksikografik)
                    if (previousNodes.TryGetValue(neighbor.NeighborId, out var existingPrev)
                        && string.CompareOrdinal(currentNodeId, existingPrev) < 0)
                    {
                        previousNodes[neighbor.NeighborId] = currentNodeId;
                    }
                }
            }
        }

        // Sonuç mesafelerini kenar yuvarlama hassasiyetiyle (4 ondalık) uyumlu hale getir
        foreach (var key in distances.Keys.ToList())
        {
            if (!double.IsPositiveInfinity(distances[key]))
            {
                distances[key] = Math.Round(distances[key], 4);
            }
        }

        return new SingleSourceShortestPathTree(sourceNodeId, distances, previousNodes);
    }

    private static void ValidateNodeExists(WarehouseGraph graph, string nodeId, string paramName, string label)
    {
        if (string.IsNullOrWhiteSpace(nodeId))
            throw new ArgumentException($"{label} düğüm kimliği boş olamaz.", paramName);

        if (!graph.Nodes.ContainsKey(nodeId))
            throw new ArgumentException($"{label} düğümü '{nodeId}' depo grafı içerisinde bulunmamaktadır.", paramName);
    }

    private static int ComparePriority((double Distance, string NodeId) x, (double Distance, string NodeId) y)
    {
        if (Math.Abs(x.Distance - y.Distance) > Epsilon)
            return x.Distance.CompareTo(y.Distance);

        return string.CompareOrdinal(x.NodeId, y.NodeId);
    }
}
