using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.WarehouseLayouts;

/// <summary>
/// Yerleşim kaydetme işleminde tekil bir ızgara hücresinin durumunu belirten DTO.
/// </summary>
public class UpdateCellItemDto
{
    public int Row { get; set; }
    public int Column { get; set; }
    public WarehouseCellType CellType { get; set; }
    public bool? IsAccessible { get; set; }
    public int? AisleNumber { get; set; }
}

/// <summary>
/// Tüm depo ızgara yerleşimini toplu ve atomik olarak kaydetme DTO'su.
/// </summary>
public class SaveWarehouseLayoutDto
{
    public Guid WarehouseId { get; set; }
    public List<UpdateCellItemDto> Cells { get; set; } = new();
}
