using BBG.RouteOpt.Application.Graph;
using BBG.RouteOpt.Application.WarehouseLayouts;
using BBG.RouteOpt.Application.Warehouses;

namespace BBG.RouteOpt.WebUI.Models.WarehouseLayouts;

public class WarehouseLayoutIndexViewModel
{
    public IReadOnlyList<WarehouseDto> Warehouses { get; set; } = Array.Empty<WarehouseDto>();
    public bool CanView { get; set; }
    public bool CanManage { get; set; }
}

public class WarehouseLayoutDesignViewModel
{
    public WarehouseLayoutDto Layout { get; set; } = null!;
    public bool CanManage { get; set; }
}

public class WarehouseLayoutGraphViewModel
{
    public WarehouseGraphDto GraphDto { get; set; } = null!;
    public bool CanManage { get; set; }
}
