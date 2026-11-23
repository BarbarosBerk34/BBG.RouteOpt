using BBG.RouteOpt.Application.Common;
using BBG.RouteOpt.Application.WarehouseLayouts;
using BBG.RouteOpt.Domain.Entities;
using BBG.RouteOpt.Domain.Enums;
using BBG.RouteOpt.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BBG.RouteOpt.Persistence.Services;

/// <summary>
/// Depo ızgara yerleşimi (WarehouseLayout) yönetim ve doğrulama servisi.
/// Hücre topolojisi ve atomik yerleşim kayıtlarını yönetir.
/// </summary>
public class WarehouseLayoutService : IWarehouseLayoutService
{
    private readonly RouteOptDbContext _dbContext;
    private readonly ILogger<WarehouseLayoutService> _logger;

    public WarehouseLayoutService(RouteOptDbContext dbContext, ILogger<WarehouseLayoutService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<WarehouseLayoutDto?> GetLayoutAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        var warehouse = await _dbContext.Warehouses
            .AsNoTracking()
            .Include(w => w.Cells)
                .ThenInclude(c => c.PickingLocations)
            .FirstOrDefaultAsync(w => w.Id == warehouseId, cancellationToken);

        if (warehouse == null)
            return null;

        var cells = warehouse.Cells
            .OrderBy(c => c.Row)
            .ThenBy(c => c.Column)
            .Select(c => new WarehouseCellDto
            {
                Id = c.Id,
                WarehouseId = c.WarehouseId,
                Row = c.Row,
                Column = c.Column,
                CellType = c.CellType,
                XCoordinate = c.XCoordinate,
                YCoordinate = c.YCoordinate,
                IsAccessible = c.IsAccessible,
                AisleNumber = c.AisleNumber,
                PickingLocationCount = c.PickingLocations.Count
            })
            .ToList();

        var walkwayCount = cells.Count(c => c.CellType == WarehouseCellType.Walkway);
        var storageRackCount = cells.Count(c => c.CellType == WarehouseCellType.StorageRack);
        var obstacleCount = cells.Count(c => c.CellType == WarehouseCellType.Obstacle);
        var depotCount = cells.Count(c => c.CellType == WarehouseCellType.Depot);
        var packingStationCount = cells.Count(c => c.CellType == WarehouseCellType.PackingStation);

        var validationErrors = new List<string>();

        // Kural: Her geçerli depo yerleşiminde tam olarak bir Depot bulunmalı (BR-011)
        if (depotCount != 1)
        {
            validationErrors.Add($"Depo yerleşiminde tam olarak bir (1) adet başlangıç noktası (Depot) bulunmalıdır. (Şu anki sayı: {depotCount})");
        }

        var totalExpectedCells = warehouse.RowCount * warehouse.ColumnCount;
        if (cells.Count < totalExpectedCells)
        {
            validationErrors.Add($"Depo ızgarasında eksik hücreler bulunmaktadır. ({cells.Count}/{totalExpectedCells} hücre tanımlı)");
        }

        // Kural: Toplama noktası olan hücrelerin StorageRack olma zorunluluğu
        var invalidPickingCells = cells
            .Where(c => c.HasPickingLocations && c.CellType != WarehouseCellType.StorageRack)
            .ToList();

        if (invalidPickingCells.Any())
        {
            validationErrors.Add($"{invalidPickingCells.Count} adet hücrede toplama noktası bulunmasına rağmen hücre tipi Depolama Rafı (StorageRack) değildir.");
        }

        return new WarehouseLayoutDto
        {
            WarehouseId = warehouse.Id,
            WarehouseCode = warehouse.Code,
            WarehouseName = warehouse.Name,
            RowCount = warehouse.RowCount,
            ColumnCount = warehouse.ColumnCount,
            Width = warehouse.Width,
            Length = warehouse.Length,
            WalkwayCount = walkwayCount,
            StorageRackCount = storageRackCount,
            ObstacleCount = obstacleCount,
            DepotCount = depotCount,
            PackingStationCount = packingStationCount,
            ValidationErrors = validationErrors,
            Cells = cells
        };
    }

    public async Task<ServiceResult> SaveLayoutAsync(
        SaveWarehouseLayoutDto dto,
        string? currentUserName = null,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await _dbContext.Warehouses
            .Include(w => w.Cells)
                .ThenInclude(c => c.PickingLocations)
            .FirstOrDefaultAsync(w => w.Id == dto.WarehouseId, cancellationToken);

        if (warehouse == null)
        {
            return ServiceResult.Failure("Yerleşimi kaydedilecek depo bulunamadı.");
        }

        if (dto.Cells == null || dto.Cells.Count == 0)
        {
            return ServiceResult.Failure("Kaydedilecek en az bir hücre verisi bulunmalıdır.");
        }

        var errors = new List<string>();

        // 1. Kural: Satır ve sütun koordinatları depo sınırları içinde olmalı
        foreach (var cell in dto.Cells)
        {
            if (cell.Row < 0 || cell.Row >= warehouse.RowCount || cell.Column < 0 || cell.Column >= warehouse.ColumnCount)
            {
                errors.Add($"Hücre ({cell.Row}, {cell.Column}) depo sınırları dışındadır. İzin verilen aralık: Satır [0..{warehouse.RowCount - 1}], Sütun [0..{warehouse.ColumnCount - 1}].");
            }

            // Hücre tipi geçerlilik kontrolü
            if (!Enum.IsDefined(typeof(WarehouseCellType), cell.CellType))
            {
                errors.Add($"Hücre ({cell.Row}, {cell.Column}) için geçersiz hücre tipi ({cell.CellType}) belirtilmiştir.");
            }
        }

        // 2. Kural: Aynı (WarehouseId, Row, Column) kombinasyonu tekrarlanmamalı
        var duplicates = dto.Cells
            .GroupBy(c => new { c.Row, c.Column })
            .Where(g => g.Count() > 1)
            .Select(g => $"({g.Key.Row}, {g.Key.Column})")
            .ToList();

        if (duplicates.Any())
        {
            errors.Add($"Aynı koordinata ait birden fazla hücre tanımı gönderilemez: {string.Join(", ", duplicates)}.");
        }

        // 3. Kural: Her geçerli depo yerleşiminde tam olarak bir Depot bulunmalı (BR-011)
        var depotCount = dto.Cells.Count(c => c.CellType == WarehouseCellType.Depot);
        if (depotCount != 1)
        {
            errors.Add($"Geçerli bir depo yerleşiminde tam olarak bir (1) adet başlangıç noktası (Depot) bulunmalıdır. Gönderilen yerleşimde {depotCount} adet Depot bulunmaktadır.");
        }

        // 4. Kural: Mevcut toplama noktalarını geçersiz hale getiren hücre değişiklikleri engellenmeli
        var cellsWithPicking = warehouse.Cells
            .Where(c => c.PickingLocations.Any())
            .ToList();

        var incomingCellMap = dto.Cells
            .GroupBy(c => (c.Row, c.Column))
            .ToDictionary(g => g.Key, g => g.First());

        foreach (var existingCell in cellsWithPicking)
        {
            if (!incomingCellMap.TryGetValue((existingCell.Row, existingCell.Column), out var updatedCell))
            {
                errors.Add($"({existingCell.Row}, {existingCell.Column}) koordinatındaki hücrede aktif toplama noktası ({existingCell.PickingLocations.Count} adet) bulunmaktadır. Bu hücre yerleşimden çıkarılamaz.");
            }
            else if (updatedCell.CellType != WarehouseCellType.StorageRack)
            {
                errors.Add($"({existingCell.Row}, {existingCell.Column}) koordinatındaki hücrede aktif toplama noktaları bulunmaktadır. Bu hücrenin tipi Depolama Rafı (StorageRack) haricinde bir tipe dönüştürülemez.");
            }
        }

        if (errors.Count > 0)
        {
            return ServiceResult.Failure(errors);
        }

        // 5. Kural: Atomik kayıt - Kısmi kayıt bırakılmamalı
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var cellWidth = warehouse.Width / warehouse.ColumnCount;
            var cellLength = warehouse.Length / warehouse.RowCount;

            var existingCellMap = warehouse.Cells.ToDictionary(c => (c.Row, c.Column));

            foreach (var incoming in dto.Cells)
            {
                var x = Math.Round((incoming.Column + 0.5) * cellWidth, 2);
                var y = Math.Round((incoming.Row + 0.5) * cellLength, 2);

                // Varsayılan erişilebilirlik (toplayıcı geçişi)
                var isAccessible = incoming.IsAccessible ?? incoming.CellType switch
                {
                    WarehouseCellType.Walkway => true,
                    WarehouseCellType.Depot => true,
                    WarehouseCellType.PackingStation => true,
                    WarehouseCellType.Obstacle => false,
                    WarehouseCellType.StorageRack => false,
                    _ => false
                };

                if (existingCellMap.TryGetValue((incoming.Row, incoming.Column), out var existingCell))
                {
                    existingCell.CellType = incoming.CellType;
                    existingCell.XCoordinate = x;
                    existingCell.YCoordinate = y;
                    existingCell.IsAccessible = isAccessible;
                    existingCell.AisleNumber = incoming.AisleNumber;
                    existingCell.UpdatedAt = DateTime.UtcNow;
                    existingCell.UpdatedBy = currentUserName;
                }
                else
                {
                    var newCell = new WarehouseCell
                    {
                        WarehouseId = warehouse.Id,
                        Row = incoming.Row,
                        Column = incoming.Column,
                        CellType = incoming.CellType,
                        XCoordinate = x,
                        YCoordinate = y,
                        IsAccessible = isAccessible,
                        AisleNumber = incoming.AisleNumber,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = currentUserName
                    };
                    await _dbContext.WarehouseCells.AddAsync(newCell, cancellationToken);
                }
            }

            // Gelen listede yer almayan eski hücreler (üzerinde toplama noktası olmadığı yukarıda doğrulandı)
            var incomingCoordinates = dto.Cells.Select(c => (c.Row, c.Column)).ToHashSet();
            var orphanCells = warehouse.Cells
                .Where(c => !incomingCoordinates.Contains((c.Row, c.Column)))
                .ToList();

            foreach (var orphan in orphanCells)
            {
                _dbContext.WarehouseCells.Remove(orphan);
            }

            warehouse.UpdatedAt = DateTime.UtcNow;
            warehouse.UpdatedBy = currentUserName;

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Depo yerleşimi atomik olarak kaydedildi: {WarehouseCode} ({WarehouseId}) - Hücre Sayısı: {Count}",
                warehouse.Code, warehouse.Id, dto.Cells.Count);

            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Yerleşim kaydedilirken veritabanı kısıt hatası oluştu. Depo: {WarehouseId}", dto.WarehouseId);
            return ServiceResult.Failure("Yerleşim kaydedilirken veritabanı kısıt hatası oluştu. Koordinatları kontrol ediniz.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Yerleşim kaydedilirken beklenmeyen bir hata oluştu. Depo: {WarehouseId}", dto.WarehouseId);
            return ServiceResult.Failure("Yerleşim kaydedilirken beklenmeyen bir hata meydana geldi.");
        }
    }

    public async Task<ServiceResult> ResetToDefaultLayoutAsync(
        Guid warehouseId,
        string? currentUserName = null,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await _dbContext.Warehouses
            .Include(w => w.Cells)
                .ThenInclude(c => c.PickingLocations)
            .FirstOrDefaultAsync(w => w.Id == warehouseId, cancellationToken);

        if (warehouse == null)
        {
            return ServiceResult.Failure("Yerleşimi sıfırlanacak depo bulunamadı.");
        }

        // Mevcut toplama noktası olan hücreleri koru
        var cellsWithPicking = warehouse.Cells
            .Where(c => c.PickingLocations.Any())
            .ToDictionary(c => (c.Row, c.Column));

        var cellList = new List<UpdateCellItemDto>();

        for (var r = 0; r < warehouse.RowCount; r++)
        {
            for (var c = 0; c < warehouse.ColumnCount; c++)
            {
                // Eğer hücrede toplama noktası varsa kesinlikle StorageRack olarak korunur
                if (cellsWithPicking.ContainsKey((r, c)))
                {
                    cellList.Add(new UpdateCellItemDto
                    {
                        Row = r,
                        Column = c,
                        CellType = WarehouseCellType.StorageRack,
                        IsAccessible = false
                    });
                }
                else if (r == 0 && c == 0)
                {
                    // (0,0) tek Depot
                    cellList.Add(new UpdateCellItemDto
                    {
                        Row = r,
                        Column = c,
                        CellType = WarehouseCellType.Depot,
                        IsAccessible = true
                    });
                }
                else
                {
                    // Diğer hücreler varsayılan Walkway (Koridor)
                    cellList.Add(new UpdateCellItemDto
                    {
                        Row = r,
                        Column = c,
                        CellType = WarehouseCellType.Walkway,
                        IsAccessible = true
                    });
                }
            }
        }

        return await SaveLayoutAsync(new SaveWarehouseLayoutDto
        {
            WarehouseId = warehouse.Id,
            Cells = cellList
        }, currentUserName, cancellationToken);
    }
}
