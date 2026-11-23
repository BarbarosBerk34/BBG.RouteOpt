using BBG.RouteOpt.Application.Common;
using BBG.RouteOpt.Application.Graph;
using BBG.RouteOpt.Domain.Entities;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.WarehouseLayouts;

/// <summary>
/// Depo ızgara hücrelerinin yürünebilirlik, komşuluk ve Depot'tan erişilebilirlik (BFS) doğrulamalarını yürüten servis.
/// PL-05 ve OR-03 kuralları uyarınca toplama noktası atanacak raf hücrelerinin erişilebilirliğini bağımsız doğrular.
/// Merkezi graf altyapısı (WarehouseGraphOptions) ile uyumlu olarak çalışır.
/// </summary>
public static class WarehouseAccessibilityValidator
{
    private static readonly WarehouseGraphOptions DefaultOptions = new();

    private static readonly (int dRow, int dCol)[] OrthogonalDirections = new[]
    {
        (-1, 0), // Yukarı
        (1, 0),  // Aşağı
        (0, -1), // Sol
        (0, 1)   // Sağ
    };

    /// <summary>
    /// Bir raf hücresinin geçerli ve yürünebilir bir koridora komşu olup olmadığını ve o koridorun
    /// Depot'tan dört yönlü koridor bağlantıları üzerinden erişilebilir olup olmadığını doğrular (PL-05).
    /// </summary>
    public static ServiceResult ValidateRackAccessibility(
        WarehouseCell targetRackCell,
        IEnumerable<WarehouseCell> allCells,
        int rowCount,
        int columnCount)
    {
        return ValidateRackAccessibility(targetRackCell, allCells, rowCount, columnCount, DefaultOptions);
    }

    /// <summary>
    /// Graf seçeneklerini dikkate alarak bir raf hücresinin Depot'tan erişilebilirliğini doğrular.
    /// </summary>
    public static ServiceResult ValidateRackAccessibility(
        WarehouseCell targetRackCell,
        IEnumerable<WarehouseCell> allCells,
        int rowCount,
        int columnCount,
        WarehouseGraphOptions? options)
    {
        options ??= DefaultOptions;

        if (targetRackCell.CellType != WarehouseCellType.StorageRack)
        {
            return ServiceResult.Failure($"Toplama noktası yalnızca Depolama Rafı (StorageRack) tipindeki bir hücreye atanabilir. Seçilen hücre tipi: {targetRackCell.CellType}.");
        }

        var depotCell = allCells.FirstOrDefault(c => c.CellType == WarehouseCellType.Depot);
        if (depotCell == null)
        {
            return ServiceResult.Failure("Depo yerleşiminde tanımlı bir başlangıç/bitiş noktası (Depot) bulunmamaktadır. Toplama noktası eklemeden önce yerleşimde bir Depot tanımlanmalıdır.");
        }

        if (!depotCell.IsAccessible)
        {
            return ServiceResult.Failure("Depot hücresi erişime kapalıdır (IsAccessible=false).");
        }

        var cellMap = allCells.ToDictionary(c => (c.Row, c.Column));

        // 1. Dört ana yöndeki komşuları bul
        var walkableNeighbors = new List<WarehouseCell>();
        foreach (var (dRow, dCol) in OrthogonalDirections)
        {
            var nRow = targetRackCell.Row + dRow;
            var nCol = targetRackCell.Column + dCol;

            if (nRow >= 0 && nRow < rowCount && nCol >= 0 && nCol < columnCount)
            {
                if (cellMap.TryGetValue((nRow, nCol), out var neighbor) && IsWalkableCell(neighbor, options))
                {
                    walkableNeighbors.Add(neighbor);
                }
            }
        }

        if (walkableNeighbors.Count == 0)
        {
            return ServiceResult.Failure(
                $"Seçilen raf hücresinin (Satır: {targetRackCell.Row}, Sütun: {targetRackCell.Column}) dört ana yönünde (yukarı, aşağı, sol, sağ) yürünebilir bir koridor hücresi bulunmamaktadır.");
        }

        // 2. Depot'tan koridorlar üzerinden BFS (Breadth-First Search) erişilebilirlik araması
        var visited = new HashSet<(int row, int col)>();
        var queue = new Queue<(int row, int col)>();

        var depotCoord = (depotCell.Row, depotCell.Column);
        visited.Add(depotCoord);
        queue.Enqueue(depotCoord);

        while (queue.Count > 0)
        {
            var (currRow, currCol) = queue.Dequeue();

            foreach (var (dRow, dCol) in OrthogonalDirections)
            {
                var nextRow = currRow + dRow;
                var nextCol = currCol + dCol;

                if (nextRow >= 0 && nextRow < rowCount && nextCol >= 0 && nextCol < columnCount)
                {
                    var nextCoord = (nextRow, nextCol);
                    if (!visited.Contains(nextCoord) && cellMap.TryGetValue(nextCoord, out var nextCell) && IsWalkableCell(nextCell, options))
                    {
                        visited.Add(nextCoord);
                        queue.Enqueue(nextCoord);
                    }
                }
            }
        }

        // 3. Komşu yürünebilir koridorlardan en az biri Depot'a bağlı mı?
        var isReachable = walkableNeighbors.Any(n => visited.Contains((n.Row, n.Column)));
        if (!isReachable)
        {
            return ServiceResult.Failure(
                $"Seçilen raf hücresi (Satır: {targetRackCell.Row}, Sütun: {targetRackCell.Column}), depo koridorları üzerinden başlangıç noktasına (Depot) erişilebilir değildir.");
        }

        return ServiceResult.Success();
    }

    /// <summary>
    /// Bir hücrenin merkezi graf kurallarına göre toplayıcı tarafından yürünebilir olup olmadığını kontrol eder.
    /// </summary>
    public static bool IsWalkableCell(WarehouseCell cell) => IsWalkableCell(cell, DefaultOptions);

    /// <summary>
    /// Belirtilen graf seçeneklerine göre bir hücrenin toplayıcı tarafından yürünebilir olup olmadığını kontrol eder.
    /// </summary>
    public static bool IsWalkableCell(WarehouseCell cell, WarehouseGraphOptions? options)
    {
        return (options ?? DefaultOptions).IsCellWalkable(cell.CellType, cell.IsAccessible);
    }
}
