using BBG.RouteOpt.Application.Common;

namespace BBG.RouteOpt.Application.Orders;

/// <summary>
/// Sipariş ve sipariş kalemleri (Order & OrderLine) yönetimi için Application servis sözleşmesi.
/// </summary>
public interface IOrderService
{
    Task<IReadOnlyList<OrderDto>> GetAllAsync(OrderFilterDto? filter = null, CancellationToken cancellationToken = default);
    Task<OrderDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Guid>> CreateAsync(CreateOrderDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(UpdateOrderDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> CancelAsync(Guid id, string? reason = null, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderProductLookupDto>> GetAvailableProductsAsync(Guid warehouseId, CancellationToken cancellationToken = default);
    Task<string> GenerateNextOrderNumberAsync(Guid warehouseId, CancellationToken cancellationToken = default);
}
