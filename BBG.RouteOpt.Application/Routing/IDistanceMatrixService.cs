using BBG.RouteOpt.Application.Graph;

namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// Mevcut depo grafı üzerinden cache'siz ve anlık (on-demand) yaklaşım düğümü seviyesinde
/// mesafe matrisi üreten ortak çekirdek servis sözleşmesi.
/// </summary>
public interface IDistanceMatrixService
{
    /// <summary>
    /// Depo grafındaki Depot ve tüm toplama noktalarının benzersiz yaklaşım düğümleri için
    /// depo bazlı mesafe matrisi oluşturur.
    /// </summary>
    DistanceMatrix BuildForWarehouse(WarehouseGraph graph);

    /// <summary>
    /// Belirli bir siparişin (veya alt kümenin) toplama noktaları ve Depot için
    /// sipariş bazlı mesafe matrisi oluşturur.
    /// </summary>
    DistanceMatrix BuildForPickingLocations(WarehouseGraph graph, IEnumerable<Guid> pickingLocationIds);

    /// <summary>
    /// Doğrudan belirtilen kilit graf düğümleri ve Depot için çekirdek mesafe matrisi oluşturur.
    /// </summary>
    DistanceMatrix BuildForNodes(
        WarehouseGraph graph,
        IEnumerable<string> keyNodeIds,
        IReadOnlyDictionary<Guid, IReadOnlyList<string>>? pickingLocationApproachNodes = null);
}
