using BBG.RouteOpt.Domain.Entities;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.Graph;

/// <summary>
/// Depo ızgara hücrelerinden ve toplama noktalarından deterministik graf modeli,
/// topoloji doğrulama sonuçları ve graf istatistikleri üreten builder servisi.
/// EF Core bağımlılığı içermez.
/// </summary>
public class WarehouseGraphBuilder : IWarehouseGraphBuilder
{
    private static readonly (int dRow, int dCol, bool isVertical)[] OrthogonalDirections = new[]
    {
        (-1, 0, true),  // Yukarı (Dikey)
        (1, 0, true),   // Aşağı (Dikey)
        (0, -1, false), // Sol (Yatay)
        (0, 1, false)   // Sağ (Yatay)
    };

    public WarehouseGraphBuildResult Build(
        Guid warehouseId,
        int rowCount,
        int columnCount,
        double width,
        double length,
        IEnumerable<WarehouseCell> cells,
        IEnumerable<PickingLocation>? pickingLocations = null,
        WarehouseGraphOptions? options = null)
    {
        options ??= new WarehouseGraphOptions();
        var cellList = cells.ToList();
        var locationList = pickingLocations?.ToList() ?? new List<PickingLocation>();

        var errors = new List<string>();
        var warnings = new List<string>();
        var unreachablePickingLocationIds = new List<Guid>();

        // 1. Hücre Boyutları ve Fiziksel Metrikler (Section 6)
        var cellWidth = columnCount > 0 ? Math.Round(width / columnCount, 4) : 1.0;
        var cellHeight = rowCount > 0 ? Math.Round(length / rowCount, 4) : 1.0;

        if (cellWidth <= 0 || cellHeight <= 0 || double.IsNaN(cellWidth) || double.IsNaN(cellHeight) || double.IsInfinity(cellWidth) || double.IsInfinity(cellHeight))
        {
            errors.Add("Depo boyutları veya ızgara satır/sütun sayıları geçersiz. Hücre genişlik ve yükseklik değerleri pozitif ve sonlu olmalıdır.");
            cellWidth = Math.Max(0.1, double.IsFinite(cellWidth) && cellWidth > 0 ? cellWidth : 1.0);
            cellHeight = Math.Max(0.1, double.IsFinite(cellHeight) && cellHeight > 0 ? cellHeight : 1.0);
        }

        // 2. Yürünebilir Düğümleri Oluştur (Section 4)
        var nodes = new Dictionary<string, GraphNode>();
        var cellCoordinateMap = new Dictionary<(int row, int col), WarehouseCell>();
        var cellIdMap = new Dictionary<Guid, WarehouseCell>();

        string? depotNodeId = null;
        var depotCells = new List<WarehouseCell>();

        foreach (var cell in cellList)
        {
            cellCoordinateMap[(cell.Row, cell.Column)] = cell;
            cellIdMap[cell.Id] = cell;

            if (cell.CellType == WarehouseCellType.Depot)
            {
                depotCells.Add(cell);
            }

            if (options.IsCellWalkable(cell.CellType, cell.IsAccessible))
            {
                var nodeId = GraphNode.CreateId(cell.Row, cell.Column);
                var x = Math.Round((cell.Column + 0.5) * cellWidth, 2);
                var y = Math.Round((cell.Row + 0.5) * cellHeight, 2);

                var node = new GraphNode(nodeId, cell.Id, cell.Row, cell.Column, x, y, cell.CellType);
                nodes[nodeId] = node;

                if (cell.CellType == WarehouseCellType.Depot)
                {
                    depotNodeId = nodeId;
                }
            }
        }

        // 3. Depot Denetimi (Section 7)
        if (depotCells.Count == 0)
        {
            errors.Add("Depo yerleşiminde tanımlı bir başlangıç/bitiş noktası (Depot) hücresi bulunmamaktadır.");
        }
        else if (depotCells.Count > 1)
        {
            errors.Add($"Depo yerleşiminde birden fazla ({depotCells.Count} adet) Depot hücresi bulunmaktadır. Her geçerli depo yerleşiminde tam olarak 1 adet Depot tanımlanmalıdır.");
        }
        else if (!depotCells[0].IsAccessible)
        {
            errors.Add("Depot hücresi erişime kapalı (IsAccessible = false) olarak işaretlenmiştir. Toplayıcılar depoya giriş yapamaz.");
        }

        // 4. Dört Yönlü Ağırlıklı Yönsüz Kenarları Oluştur (Section 5 & 6)
        var edges = new HashSet<GraphEdge>();
        foreach (var node in nodes.Values)
        {
            foreach (var (dRow, dCol, isVertical) in OrthogonalDirections)
            {
                var nRow = node.Row + dRow;
                var nCol = node.Column + dCol;

                // Izgara sınırları kontrolü
                if (nRow >= 0 && nRow < rowCount && nCol >= 0 && nCol < columnCount)
                {
                    var neighborId = GraphNode.CreateId(nRow, nCol);
                    if (nodes.ContainsKey(neighborId))
                    {
                        var weight = isVertical ? cellHeight : cellWidth;
                        var edge = new GraphEdge(node.Id, neighborId, weight);
                        edges.Add(edge);
                    }
                }
            }
        }

        // 5. Toplama Noktaları Koridor Bağlantılarını Kur (Section 8)
        var pickingLocationConnections = new Dictionary<Guid, List<string>>();

        foreach (var loc in locationList)
        {
            WarehouseCell? rackCell = null;
            if (loc.WarehouseCell != null)
            {
                rackCell = loc.WarehouseCell;
            }
            else if (cellIdMap.TryGetValue(loc.WarehouseCellId, out var mappedCell))
            {
                rackCell = mappedCell;
            }

            if (rackCell == null || rackCell.CellType != WarehouseCellType.StorageRack)
            {
                errors.Add($"'{loc.LocationCode}' toplama noktası geçerli bir depolama rafı (StorageRack) hücresine bağlı değildir.");
                pickingLocationConnections[loc.Id] = new List<string>();
                continue;
            }

            var accessibleNeighborNodeIds = new List<string>();
            foreach (var (dRow, dCol, _) in OrthogonalDirections)
            {
                var nRow = rackCell.Row + dRow;
                var nCol = rackCell.Column + dCol;

                if (nRow >= 0 && nRow < rowCount && nCol >= 0 && nCol < columnCount)
                {
                    var neighborNodeId = GraphNode.CreateId(nRow, nCol);
                    if (nodes.ContainsKey(neighborNodeId))
                    {
                        accessibleNeighborNodeIds.Add(neighborNodeId);
                    }
                }
            }

            pickingLocationConnections[loc.Id] = accessibleNeighborNodeIds;
        }

        // 6. Graf Modelini Oluştur
        var graph = new WarehouseGraph(
            warehouseId,
            nodes.Values,
            edges,
            depotNodeId,
            pickingLocationConnections);

        // 7. Depot'tan BFS Erişilebilirlik Analizi (Section 9)
        var reachableNodes = new HashSet<string>();
        if (!string.IsNullOrEmpty(depotNodeId) && nodes.ContainsKey(depotNodeId))
        {
            var queue = new Queue<string>();
            reachableNodes.Add(depotNodeId);
            queue.Enqueue(depotNodeId);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var neighbor in graph.GetNeighbors(current))
                {
                    if (!reachableNodes.Contains(neighbor.NeighborId))
                    {
                        reachableNodes.Add(neighbor.NeighborId);
                        queue.Enqueue(neighbor.NeighborId);
                    }
                }
            }
        }

        // Erişilemeyen düğümler (Bağlantısız koridor adacıkları -> Uyarı)
        var unreachableNodeIds = nodes.Keys.Where(id => !reachableNodes.Contains(id)).ToList();
        if (unreachableNodeIds.Count > 0)
        {
            warnings.Add($"Depoda Depot'tan erişilemeyen {unreachableNodeIds.Count} adet bağlantısız yürünebilir koridor düğümü tespit edildi.");
        }

        // 8. Bağlantılı Bileşen Sayısını Hesapla (Section 11)
        var visitedForComponents = new HashSet<string>();
        int componentCount = 0;

        foreach (var nodeId in nodes.Keys)
        {
            if (!visitedForComponents.Contains(nodeId))
            {
                componentCount++;
                var cQueue = new Queue<string>();
                visitedForComponents.Add(nodeId);
                cQueue.Enqueue(nodeId);

                while (cQueue.Count > 0)
                {
                    var curr = cQueue.Dequeue();
                    foreach (var neighbor in graph.GetNeighbors(curr))
                    {
                        if (!visitedForComponents.Contains(neighbor.NeighborId))
                        {
                            visitedForComponents.Add(neighbor.NeighborId);
                            cQueue.Enqueue(neighbor.NeighborId);
                        }
                    }
                }
            }
        }

        // 9. Toplama Noktası Erişilebilirlik Doğrulaması (Section 9)
        int reachableActiveLocationCount = 0;
        int unreachableActiveLocationCount = 0;
        var activeLocations = locationList.Where(l => l.IsActive).ToList();

        foreach (var loc in locationList)
        {
            var neighborNodeIds = pickingLocationConnections.GetValueOrDefault(loc.Id, new List<string>());

            if (neighborNodeIds.Count == 0)
            {
                if (loc.IsActive)
                {
                    errors.Add($"'{loc.LocationCode}' aktif toplama noktasının dört ana yönünde (yukarı, aşağı, sol, sağ) yürünebilir bir koridor hücresi bulunmamaktadır.");
                    unreachablePickingLocationIds.Add(loc.Id);
                    unreachableActiveLocationCount++;
                }
                else
                {
                    warnings.Add($"'{loc.LocationCode}' pasif toplama noktasının komşuluğunda yürünebilir koridor hücresi bulunmamaktadır.");
                }
                continue;
            }

            // Komşu koridorlardan en az biri Depot'a bağlı mı?
            var isReachableFromDepot = neighborNodeIds.Any(id => reachableNodes.Contains(id));

            if (isReachableFromDepot)
            {
                if (loc.IsActive)
                {
                    reachableActiveLocationCount++;
                }
            }
            else
            {
                if (loc.IsActive)
                {
                    errors.Add($"'{loc.LocationCode}' aktif toplama noktası depo koridorları üzerinden başlangıç noktasına (Depot) erişilebilir değildir.");
                    unreachablePickingLocationIds.Add(loc.Id);
                    unreachableActiveLocationCount++;
                }
                else
                {
                    warnings.Add($"'{loc.LocationCode}' pasif toplama noktası Depot'tan erişilebilir bir koridor bağlantısına sahip değildir.");
                }
            }
        }

        // 10. İstatistikleri Hesapla (Section 11)
        var totalCellCount = rowCount * columnCount;
        var walkableNodeCount = nodes.Count;
        var undirectedEdgeCount = edges.Count;
        var totalEdgeLength = Math.Round(edges.Sum(e => e.Weight), 2);
        var averageDegree = walkableNodeCount > 0
            ? Math.Round((2.0 * undirectedEdgeCount) / walkableNodeCount, 2)
            : 0.0;

        var statistics = new WarehouseGraphStatistics
        {
            TotalCellCount = totalCellCount,
            WalkableNodeCount = walkableNodeCount,
            UndirectedEdgeCount = undirectedEdgeCount,
            ReachableNodeCount = reachableNodes.Count,
            UnreachableNodeCount = unreachableNodeIds.Count,
            ActivePickingLocationCount = activeLocations.Count,
            ReachablePickingLocationCount = reachableActiveLocationCount,
            UnreachablePickingLocationCount = unreachableActiveLocationCount,
            ConnectedComponentCount = componentCount,
            TotalEdgeLength = totalEdgeLength,
            AverageDegree = averageDegree
        };

        var validationResult = new GraphValidationResult(
            errors,
            warnings,
            unreachableNodeIds,
            unreachablePickingLocationIds);

        return new WarehouseGraphBuildResult(graph, validationResult, statistics);
    }
}
