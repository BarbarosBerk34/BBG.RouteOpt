using BBG.RouteOpt.Application.Common;

namespace BBG.RouteOpt.Application.PickingLocations;

/// <summary>
/// Toplama noktası yönetimi CRUD ve iş kuralları için Application servis sözleşmesi.
/// </summary>
public interface IPickingLocationService
{
    Task<IReadOnlyList<PickingLocationDto>> GetAllAsync(Guid? warehouseId = null, CancellationToken cancellationToken = default);
    Task<PickingLocationDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Guid>> CreateAsync(CreatePickingLocationDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(UpdatePickingLocationDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult> ToggleStatusAsync(Guid id, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PickingLocationLookupDto>> GetLookupAsync(Guid warehouseId, bool onlyActive = true, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EligibleRackCellDto>> GetEligibleRackCellsAsync(Guid warehouseId, CancellationToken cancellationToken = default);
}
