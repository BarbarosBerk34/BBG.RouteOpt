namespace BBG.RouteOpt.Application.Warehouses;

/// <summary>
/// Depo güncelleme komut/girdi modeli.
/// </summary>
public class UpdateWarehouseDto
{
    public Guid Id { get; set; }
    public Guid? WarehouseTemplateId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    public double Width { get; set; }
    public double Length { get; set; }
    public bool IsActive { get; set; }
}
