using BBG.RouteOpt.Application.Products;

namespace BBG.RouteOpt.Application.PickingLocations;

/// <summary>
/// Toplama noktası ayrıntılı detay DTO'su (Bağlı ürünler ve hücre metrikleri ile).
/// </summary>
public class PickingLocationDetailDto : PickingLocationDto
{
    public double XCoordinate { get; set; }
    public double YCoordinate { get; set; }
    public int? AisleNumber { get; set; }

    public IReadOnlyList<ProductSummaryDto> Products { get; set; } = Array.Empty<ProductSummaryDto>();
}
