using BBG.RouteOpt.Application.Common;

namespace BBG.RouteOpt.Application.Warehouses;

/// <summary>
/// Depo yönetimi CRUD ve iş kuralları için Application servis sözleşmesi.
/// </summary>
public interface IWarehouseService
{
    Task<IReadOnlyList<WarehouseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<WarehouseDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<WarehouseDto?> GetSummaryByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Guid>> CreateAsync(CreateWarehouseDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(UpdateWarehouseDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WarehouseTemplateLookupDto>> GetTemplatesLookupAsync(CancellationToken cancellationToken = default);
}
