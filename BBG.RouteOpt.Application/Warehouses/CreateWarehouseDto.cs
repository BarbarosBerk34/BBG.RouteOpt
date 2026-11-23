namespace BBG.RouteOpt.Application.Warehouses;

/// <summary>
/// Yeni depo oluşturma komut/girdi modeli.
/// </summary>
public class CreateWarehouseDto
{
    public Guid? WarehouseTemplateId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    public double Width { get; set; }
    public double Length { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Depo oluşturulduğunda varsayılan ızgara hücrelerinin (tamamı koridor, (0,0) Depot) otomatik üretilip üretilmeyeceği.
    /// </summary>
    public bool InitializeDefaultGrid { get; set; } = true;
}
