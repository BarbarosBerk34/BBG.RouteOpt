using BBG.RouteOpt.Application.Common;

namespace BBG.RouteOpt.Application.WarehouseLayouts;

/// <summary>
/// Depo ızgara yerleşimi yönetimi ve doğrulama kuralları için Application servis sözleşmesi.
/// </summary>
public interface IWarehouseLayoutService
{
    Task<WarehouseLayoutDto?> GetLayoutAsync(Guid warehouseId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SaveLayoutAsync(SaveWarehouseLayoutDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> ResetToDefaultLayoutAsync(Guid warehouseId, string? currentUserName = null, CancellationToken cancellationToken = default);
}
