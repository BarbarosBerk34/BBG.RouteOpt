namespace BBG.RouteOpt.Application.Graph;

/// <summary>
/// Bir düğümün komşuluk bağlantısını temsil eden hafif veri yapısı.
/// </summary>
public readonly record struct GraphNeighbor(string NeighborId, double Weight);

/// <summary>
/// Depo ızgarasından türetilmiş ağırlıklı, yönsüz rota grafı modeli.
/// Koleksiyonları dışarıdan değiştirilemez (read-only) olup algoritmalar tarafından güvenle tüketilebilir.
/// </summary>
public class WarehouseGraph
{
    private readonly Dictionary<string, GraphNode> _nodes;
    private readonly List<GraphEdge> _edges;
    private readonly Dictionary<string, List<GraphNeighbor>> _adjacencyList;
    private readonly Dictionary<Guid, List<string>> _pickingLocationConnections;

    /// <summary>
    /// Grafın ait olduğu deponun kimliği.
    /// </summary>
    public Guid WarehouseId { get; }

    /// <summary>
    /// Depodaki Depot (başlangıç/bitiş noktası) hücresine karşılık gelen düğüm kimliği.
    /// Depoda Depot bulunmuyorsa null döner.
    /// </summary>
    public string? DepotNodeId { get; }

    /// <summary>
    /// Graf içindeki tüm yürünebilir düğümler.
    /// </summary>
    public IReadOnlyDictionary<string, GraphNode> Nodes => _nodes;

    /// <summary>
    /// Graf içindeki tüm yönsüz kenarlar.
    /// </summary>
    public IReadOnlyList<GraphEdge> Edges => _edges;

    /// <summary>
    /// Her düğüm için komşuluk listesi (NeighborId, Weight).
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<GraphNeighbor>> AdjacencyList { get; }

    /// <summary>
    /// Toplama noktalarının (PickingLocation.Id) erişebildiği komşu koridor düğüm kimlikleri listesi.
    /// Bir raf birden fazla yürünebilir koridor düğümüne komşu olabilir.
    /// </summary>
    public IReadOnlyDictionary<Guid, IReadOnlyList<string>> PickingLocationConnections { get; }

    public WarehouseGraph(
        Guid warehouseId,
        IEnumerable<GraphNode> nodes,
        IEnumerable<GraphEdge> edges,
        string? depotNodeId,
        IDictionary<Guid, List<string>>? pickingLocationConnections = null)
    {
        WarehouseId = warehouseId;
        DepotNodeId = depotNodeId;

        _nodes = nodes.ToDictionary(n => n.Id);
        _edges = edges.ToList();

        // Çift yönlü komşuluk listesini kur
        _adjacencyList = new Dictionary<string, List<GraphNeighbor>>();
        foreach (var nodeKey in _nodes.Keys)
        {
            _adjacencyList[nodeKey] = new List<GraphNeighbor>();
        }

        foreach (var edge in _edges)
        {
            if (_adjacencyList.TryGetValue(edge.FromNodeId, out var fromNeighbors))
            {
                fromNeighbors.Add(new GraphNeighbor(edge.ToNodeId, edge.Weight));
            }

            if (_adjacencyList.TryGetValue(edge.ToNodeId, out var toNeighbors))
            {
                toNeighbors.Add(new GraphNeighbor(edge.FromNodeId, edge.Weight));
            }
        }

        AdjacencyList = _adjacencyList.ToDictionary(
            kvp => kvp.Key,
            kvp => (IReadOnlyList<GraphNeighbor>)kvp.Value.AsReadOnly());

        _pickingLocationConnections = pickingLocationConnections != null
            ? new Dictionary<Guid, List<string>>(pickingLocationConnections)
            : new Dictionary<Guid, List<string>>();

        PickingLocationConnections = _pickingLocationConnections.ToDictionary(
            kvp => kvp.Key,
            kvp => (IReadOnlyList<string>)kvp.Value.AsReadOnly());
    }

    /// <summary>
    /// Belirtilen kimliğe sahip düğümü döner. Bulunamazsa KeyNotFoundException fırlatır.
    /// </summary>
    public GraphNode GetNode(string nodeId) => _nodes[nodeId];

    /// <summary>
    /// Belirtilen kimliğe sahip düğümü güvenle sorgular.
    /// </summary>
    public bool TryGetNode(string nodeId, out GraphNode? node) => _nodes.TryGetValue(nodeId, out node);

    /// <summary>
    /// Bir düğümün tüm komşularını döner.
    /// </summary>
    public IReadOnlyList<GraphNeighbor> GetNeighbors(string nodeId)
    {
        if (_adjacencyList.TryGetValue(nodeId, out var neighbors))
        {
            return neighbors;
        }

        return Array.Empty<GraphNeighbor>();
    }

    /// <summary>
    /// Bir toplama noktasına ait yürünebilir komşu koridor düğüm kimliklerini döner.
    /// </summary>
    public IReadOnlyList<string> GetPickingLocationNeighbors(Guid pickingLocationId)
    {
        if (_pickingLocationConnections.TryGetValue(pickingLocationId, out var neighbors))
        {
            return neighbors;
        }

        return Array.Empty<string>();
    }

    /// <summary>
    /// İki düğüm arasında doğrudan bir kenar bulunup bulunmadığını kontrol eder.
    /// </summary>
    public bool HasEdge(string fromNodeId, string toNodeId)
    {
        if (!_adjacencyList.TryGetValue(fromNodeId, out var neighbors))
            return false;

        return neighbors.Any(n => n.NeighborId == toNodeId);
    }
}
