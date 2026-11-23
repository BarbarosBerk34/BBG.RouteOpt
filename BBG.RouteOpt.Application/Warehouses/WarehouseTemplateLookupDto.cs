namespace BBG.RouteOpt.Application.Warehouses;

/// <summary>
/// Depo oluşturma ve düzenleme ekranlarında şablon seçimi için özet liste nesnesi.
/// </summary>
public class WarehouseTemplateLookupDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    public double CellWidth { get; set; }
    public double CellLength { get; set; }
    public double AisleWidth { get; set; }
}
