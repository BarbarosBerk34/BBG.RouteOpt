using BBG.RouteOpt.Application.Graph;

namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// Ağırlıklı, yönsüz depo grafı üzerinde Dijkstra en kısa yol algoritması sözleşmesi.
/// </summary>
public interface IDijkstraShortestPathService
{
    /// <summary>
    /// Belirtilen başlangıç düğümünden grafın tüm erişilebilir düğümlerine olan en kısa yol ağacını hesaplar.
    /// Sonuç birden fazla hedef düğüm için yeniden kullanılabilir.
    /// </summary>
    SingleSourceShortestPathTree ComputeSingleSource(WarehouseGraph graph, string sourceNodeId);

    /// <summary>
    /// Belirtilen iki düğüm arasındaki en kısa yolu ve travers edilen kenarları hesaplar.
    /// </summary>
    ShortestPathResult FindShortestPath(WarehouseGraph graph, string sourceNodeId, string targetNodeId);
}
