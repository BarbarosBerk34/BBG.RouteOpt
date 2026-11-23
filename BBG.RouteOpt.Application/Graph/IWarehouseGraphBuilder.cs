using BBG.RouteOpt.Domain.Entities;

namespace BBG.RouteOpt.Application.Graph;

/// <summary>
/// Graf oluşturma sonucu ve ilişkili topolojik analiz çıktılarını içeren kapsülleyici nesne.
/// </summary>
public record WarehouseGraphBuildResult(
    WarehouseGraph Graph,
    GraphValidationResult Validation,
    WarehouseGraphStatistics Statistics);

/// <summary>
/// Depo ızgara hücrelerinden ve toplama lokasyonlarından bağımsız, test edilebilir graf modeli üreten sözleşme.
/// Hiçbir EF Core veya veritabanı bağımlılığı içermez; deterministik çalışır.
/// </summary>
public interface IWarehouseGraphBuilder
{
    /// <summary>
    /// Verilen depo ölçüleri, ızgara hücreleri ve toplama noktalarından ağırlıklı yönsüz graf modelini oluşturur.
    /// </summary>
    WarehouseGraphBuildResult Build(
        Guid warehouseId,
        int rowCount,
        int columnCount,
        double width,
        double length,
        IEnumerable<WarehouseCell> cells,
        IEnumerable<PickingLocation>? pickingLocations = null,
        WarehouseGraphOptions? options = null);
}
