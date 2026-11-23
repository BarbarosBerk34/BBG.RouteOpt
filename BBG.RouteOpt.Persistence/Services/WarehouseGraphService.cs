using BBG.RouteOpt.Application.Graph;
using BBG.RouteOpt.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BBG.RouteOpt.Persistence.Services;

/// <summary>
/// Depo grafını veritabanı ızgara hücrelerinden okuyan ve oluşturan salt-okunur servis implementasyonu.
/// </summary>
public class WarehouseGraphService : IWarehouseGraphService
{
    private readonly RouteOptDbContext _dbContext;
    private readonly IWarehouseGraphBuilder _graphBuilder;
    private readonly ILogger<WarehouseGraphService> _logger;

    public WarehouseGraphService(
        RouteOptDbContext dbContext,
        IWarehouseGraphBuilder graphBuilder,
        ILogger<WarehouseGraphService> logger)
    {
        _dbContext = dbContext;
        _graphBuilder = graphBuilder;
        _logger = logger;
    }

    public async Task<WarehouseGraphBuildResult?> GetGraphAsync(
        Guid warehouseId,
        WarehouseGraphOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await _dbContext.Warehouses
            .AsNoTracking()
            .Include(w => w.Cells)
            .Include(w => w.PickingLocations)
                .ThenInclude(pl => pl.WarehouseCell)
            .FirstOrDefaultAsync(w => w.Id == warehouseId, cancellationToken);

        if (warehouse == null)
        {
            _logger.LogWarning("Graf oluşturulacak depo bulunamadı: {WarehouseId}", warehouseId);
            return null;
        }

        return _graphBuilder.Build(
            warehouse.Id,
            warehouse.RowCount,
            warehouse.ColumnCount,
            warehouse.Width,
            warehouse.Length,
            warehouse.Cells,
            warehouse.PickingLocations,
            options);
    }

    public async Task<WarehouseGraphDto?> GetGraphDtoAsync(
        Guid warehouseId,
        WarehouseGraphOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await _dbContext.Warehouses
            .AsNoTracking()
            .Include(w => w.Cells)
            .Include(w => w.PickingLocations)
                .ThenInclude(pl => pl.WarehouseCell)
            .FirstOrDefaultAsync(w => w.Id == warehouseId, cancellationToken);

        if (warehouse == null)
        {
            return null;
        }

        var buildResult = _graphBuilder.Build(
            warehouse.Id,
            warehouse.RowCount,
            warehouse.ColumnCount,
            warehouse.Width,
            warehouse.Length,
            warehouse.Cells,
            warehouse.PickingLocations,
            options);

        var reachableNodeSet = new HashSet<string>(
            buildResult.Graph.Nodes.Keys.Except(buildResult.Validation.UnreachableNodeIds));

        var cellWidth = warehouse.ColumnCount > 0 ? Math.Round(warehouse.Width / warehouse.ColumnCount, 4) : 1.0;
        var cellHeight = warehouse.RowCount > 0 ? Math.Round(warehouse.Length / warehouse.RowCount, 4) : 1.0;

        // DTO dönüşümü
        var nodeDtos = buildResult.Graph.Nodes.Values.Select(n => new GraphNodeDto
        {
            Id = n.Id,
            WarehouseCellId = n.WarehouseCellId,
            Row = n.Row,
            Column = n.Column,
            X = n.X,
            Y = n.Y,
            CellType = n.CellType,
            IsDepot = n.IsDepot,
            IsReachable = reachableNodeSet.Contains(n.Id)
        }).OrderBy(n => n.Row).ThenBy(n => n.Column).ToList();

        var edgeDtos = buildResult.Graph.Edges.Select(e => new GraphEdgeDto
        {
            FromNodeId = e.FromNodeId,
            ToNodeId = e.ToNodeId,
            Weight = e.Weight
        }).ToList();

        var unreachableLocSet = new HashSet<Guid>(buildResult.Validation.UnreachablePickingLocationIds);
        var locationDtos = warehouse.PickingLocations.Select(l =>
        {
            var accessibleNodes = buildResult.Graph.GetPickingLocationNeighbors(l.Id).ToList();
            var rackCell = l.WarehouseCell;
            return new GraphPickingLocationDto
            {
                PickingLocationId = l.Id,
                LocationCode = l.LocationCode,
                Aisle = l.Aisle,
                Rack = l.Rack,
                Shelf = l.Shelf,
                CellRow = rackCell?.Row ?? 0,
                CellColumn = rackCell?.Column ?? 0,
                IsActive = l.IsActive,
                AccessibleNodeIds = accessibleNodes,
                IsReachable = l.IsActive ? !unreachableLocSet.Contains(l.Id) : accessibleNodes.Any(id => reachableNodeSet.Contains(id))
            };
        }).OrderBy(l => l.LocationCode).ToList();

        var gridCellDtos = warehouse.Cells.Select(c => new GraphGridCellDto
        {
            Row = c.Row,
            Column = c.Column,
            CellType = c.CellType,
            IsAccessible = c.IsAccessible,
            NodeId = buildResult.Graph.Nodes.ContainsKey(GraphNode.CreateId(c.Row, c.Column))
                ? GraphNode.CreateId(c.Row, c.Column)
                : null
        }).OrderBy(c => c.Row).ThenBy(c => c.Column).ToList();

        return new WarehouseGraphDto
        {
            WarehouseId = warehouse.Id,
            WarehouseCode = warehouse.Code,
            WarehouseName = warehouse.Name,
            RowCount = warehouse.RowCount,
            ColumnCount = warehouse.ColumnCount,
            Width = warehouse.Width,
            Length = warehouse.Length,
            CellWidth = cellWidth,
            CellHeight = cellHeight,
            DepotNodeId = buildResult.Graph.DepotNodeId,
            Nodes = nodeDtos,
            Edges = edgeDtos,
            PickingLocations = locationDtos,
            GridCells = gridCellDtos,
            Statistics = buildResult.Statistics,
            Validation = buildResult.Validation
        };
    }

    public async Task<GraphValidationResult?> ValidateGraphAsync(
        Guid warehouseId,
        WarehouseGraphOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var result = await GetGraphAsync(warehouseId, options, cancellationToken);
        return result?.Validation;
    }

    public async Task<WarehouseGraphStatistics?> GetStatisticsAsync(
        Guid warehouseId,
        WarehouseGraphOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var result = await GetGraphAsync(warehouseId, options, cancellationToken);
        return result?.Statistics;
    }
}
