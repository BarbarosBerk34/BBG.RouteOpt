namespace BBG.RouteOpt.Application.Graph;

/// <summary>
/// Depo grafının veritabanından çekilmesi, oluşturulması, topoloji doğrulaması ve istatistiklerinin sorgulanması için servis sözleşmesi.
/// Tamamen salt-okunur (read-only) çalışır; veritabanına hiçbir veri yazmaz.
/// </summary>
public interface IWarehouseGraphService
{
    /// <summary>
    /// Belirtilen depo için graf modelini oluşturur ve görselleştirme DTO'su ile birlikte döner.
    /// Depo bulunamazsa null döner.
    /// </summary>
    Task<WarehouseGraphDto?> GetGraphDtoAsync(
        Guid warehouseId,
        WarehouseGraphOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Belirtilen depo için saf graf nesnesini ve doğrulama/istatistik paketini döner.
    /// </summary>
    Task<WarehouseGraphBuildResult?> GetGraphAsync(
        Guid warehouseId,
        WarehouseGraphOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Yalnızca graf doğrulama sonucunu döner.
    /// </summary>
    Task<GraphValidationResult?> ValidateGraphAsync(
        Guid warehouseId,
        WarehouseGraphOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Yalnızca graf topolojik istatistiklerini döner.
    /// </summary>
    Task<WarehouseGraphStatistics?> GetStatisticsAsync(
        Guid warehouseId,
        WarehouseGraphOptions? options = null,
        CancellationToken cancellationToken = default);
}
