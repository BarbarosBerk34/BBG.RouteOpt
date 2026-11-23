using BBG.RouteOpt.Application.Common;

namespace BBG.RouteOpt.Application.Products;

/// <summary>
/// Ürün yönetimi (SKU) CRUD ve iş kuralları için Application servis sözleşmesi.
/// </summary>
public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync(ProductFilterDto? filter = null, CancellationToken cancellationToken = default);
    Task<ProductDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Guid>> CreateAsync(CreateProductDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(UpdateProductDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult> ToggleStatusAsync(Guid id, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(Guid? warehouseId = null, CancellationToken cancellationToken = default);
}
