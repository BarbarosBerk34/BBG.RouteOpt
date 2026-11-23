using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.Graph;

public class GraphNodeDto
{
    public string Id { get; set; } = string.Empty;
    public Guid WarehouseCellId { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public WarehouseCellType CellType { get; set; }
    public bool IsDepot { get; set; }
    public bool IsReachable { get; set; }
}

public class GraphEdgeDto
{
    public string FromNodeId { get; set; } = string.Empty;
    public string ToNodeId { get; set; } = string.Empty;
    public double Weight { get; set; }
}

public class GraphPickingLocationDto
{
    public Guid PickingLocationId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public string? Aisle { get; set; }
    public string? Rack { get; set; }
    public string? Shelf { get; set; }
    public int CellRow { get; set; }
    public int CellColumn { get; set; }
    public bool IsActive { get; set; }
    public List<string> AccessibleNodeIds { get; set; } = new();
    public bool IsReachable { get; set; }
}

public class GraphGridCellDto
{
    public int Row { get; set; }
    public int Column { get; set; }
    public WarehouseCellType CellType { get; set; }
    public bool IsAccessible { get; set; }
    public string? NodeId { get; set; }
}

public class WarehouseGraphDto
{
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    public double Width { get; set; }
    public double Length { get; set; }
    public double CellWidth { get; set; }
    public double CellHeight { get; set; }
    public string? DepotNodeId { get; set; }

    public List<GraphNodeDto> Nodes { get; set; } = new();
    public List<GraphEdgeDto> Edges { get; set; } = new();
    public List<GraphPickingLocationDto> PickingLocations { get; set; } = new();
    public List<GraphGridCellDto> GridCells { get; set; } = new();

    public WarehouseGraphStatistics Statistics { get; set; } = null!;
    public GraphValidationResult Validation { get; set; } = null!;
}
