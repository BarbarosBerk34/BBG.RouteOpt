using BBG.RouteOpt.Application.Common;
using BBG.RouteOpt.Application.PickingLocations;
using BBG.RouteOpt.Application.Products;
using BBG.RouteOpt.Application.WarehouseLayouts;
using BBG.RouteOpt.Domain.Entities;
using BBG.RouteOpt.Domain.Enums;
using BBG.RouteOpt.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BBG.RouteOpt.Persistence.Services;

/// <summary>
/// Toplama noktası (PickingLocation) CRUD ve iş kuralları servisi.
/// </summary>
public class PickingLocationService : IPickingLocationService
{
    private readonly RouteOptDbContext _dbContext;
    private readonly ILogger<PickingLocationService> _logger;

    public PickingLocationService(RouteOptDbContext dbContext, ILogger<PickingLocationService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IReadOnlyList<PickingLocationDto>> GetAllAsync(Guid? warehouseId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.PickingLocations
            .AsNoTracking()
            .Include(l => l.Warehouse)
            .Include(l => l.WarehouseCell)
            .Include(l => l.Products)
            .Include(l => l.OrderLines)
            .AsQueryable();

        if (warehouseId.HasValue && warehouseId.Value != Guid.Empty)
        {
            query = query.Where(l => l.WarehouseId == warehouseId.Value);
        }

        var locations = await query
            .OrderBy(l => l.Warehouse.Code)
            .ThenBy(l => l.LocationCode)
            .Select(l => new PickingLocationDto
            {
                Id = l.Id,
                WarehouseId = l.WarehouseId,
                WarehouseCode = l.Warehouse.Code,
                WarehouseName = l.Warehouse.Name,
                WarehouseCellId = l.WarehouseCellId,
                CellRow = l.WarehouseCell.Row,
                CellColumn = l.WarehouseCell.Column,
                LocationCode = l.LocationCode,
                Aisle = l.Aisle,
                Rack = l.Rack,
                Shelf = l.Shelf,
                Position = l.Position,
                Side = l.Side,
                IsActive = l.IsActive,
                ProductCount = l.Products.Count,
                OrderLineCount = l.OrderLines.Count,
                CreatedAt = l.CreatedAt,
                UpdatedAt = l.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return locations;
    }

    public async Task<PickingLocationDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var location = await _dbContext.PickingLocations
            .AsNoTracking()
            .Include(l => l.Warehouse)
            .Include(l => l.WarehouseCell)
            .Include(l => l.Products)
            .Include(l => l.OrderLines)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (location == null)
            return null;

        return new PickingLocationDetailDto
        {
            Id = location.Id,
            WarehouseId = location.WarehouseId,
            WarehouseCode = location.Warehouse.Code,
            WarehouseName = location.Warehouse.Name,
            WarehouseCellId = location.WarehouseCellId,
            CellRow = location.WarehouseCell.Row,
            CellColumn = location.WarehouseCell.Column,
            XCoordinate = location.WarehouseCell.XCoordinate,
            YCoordinate = location.WarehouseCell.YCoordinate,
            AisleNumber = location.WarehouseCell.AisleNumber,
            LocationCode = location.LocationCode,
            Aisle = location.Aisle,
            Rack = location.Rack,
            Shelf = location.Shelf,
            Position = location.Position,
            Side = location.Side,
            IsActive = location.IsActive,
            ProductCount = location.Products.Count,
            OrderLineCount = location.OrderLines.Count,
            CreatedAt = location.CreatedAt,
            UpdatedAt = location.UpdatedAt,
            Products = location.Products
                .OrderBy(p => p.Sku)
                .Select(p => new ProductSummaryDto
                {
                    Id = p.Id,
                    Sku = p.Sku,
                    Name = p.Name,
                    Category = p.Category,
                    Weight = p.Weight,
                    IsActive = p.IsActive
                })
                .ToList()
        };
    }

    public async Task<ServiceResult<Guid>> CreateAsync(
        CreatePickingLocationDto dto,
        string? currentUserName = null,
        CancellationToken cancellationToken = default)
    {
        // Alan format doğrulamaları
        var validationErrors = ValidatePickingLocationInputs(dto.LocationCode, dto.Aisle, dto.Rack, dto.Shelf, dto.Position);
        if (validationErrors.Count > 0)
        {
            return ServiceResult<Guid>.Failure(validationErrors);
        }

        var normalizedCode = dto.LocationCode.Trim();

        // PL-03 — Adres kodu benzersizliği
        var codeExists = await _dbContext.PickingLocations
            .AnyAsync(l => l.WarehouseId == dto.WarehouseId && l.LocationCode == normalizedCode, cancellationToken);

        if (codeExists)
        {
            return ServiceResult<Guid>.Failure($"Bu depoda '{normalizedCode}' adres koduna sahip bir toplama noktası zaten mevcuttur.");
        }

        // Depoyu yükle
        var warehouse = await _dbContext.Warehouses
            .Include(w => w.Cells)
            .FirstOrDefaultAsync(w => w.Id == dto.WarehouseId, cancellationToken);

        if (warehouse == null)
        {
            return ServiceResult<Guid>.Failure("Belirtilen depo sistemde bulunamadı.");
        }

        // PL-01 — Depo eşleşmesi
        var cell = warehouse.Cells.FirstOrDefault(c => c.Id == dto.WarehouseCellId);
        if (cell == null)
        {
            return ServiceResult<Guid>.Failure("Seçilen ızgara hücresi bu depoya ait değildir veya bulunamadı.");
        }

        // PL-02 — Raf hücresi kontrolü
        if (cell.CellType != WarehouseCellType.StorageRack)
        {
            return ServiceResult<Guid>.Failure("Toplama noktası yalnızca Depolama Rafı (StorageRack) tipindeki bir hücreye atanabilir.");
        }

        // PL-04 — Koordinat sınır kontrolü
        if (cell.Row < 0 || cell.Row >= warehouse.RowCount || cell.Column < 0 || cell.Column >= warehouse.ColumnCount)
        {
            return ServiceResult<Guid>.Failure($"Seçilen hücre koordinatları ({cell.Row}, {cell.Column}) depo sınırları dışındadır.");
        }

        // PL-05 — Depot ve koridor erişilebilirlik kontrolü (BFS)
        var accessibilityResult = WarehouseAccessibilityValidator.ValidateRackAccessibility(
            cell, warehouse.Cells, warehouse.RowCount, warehouse.ColumnCount);

        if (!accessibilityResult.Succeeded)
        {
            return ServiceResult<Guid>.Failure(accessibilityResult.ErrorMessage ?? "Hücre erişilebilir değildir.");
        }

        var pickingLocation = new PickingLocation
        {
            WarehouseId = dto.WarehouseId,
            WarehouseCellId = dto.WarehouseCellId,
            LocationCode = normalizedCode,
            Aisle = string.IsNullOrWhiteSpace(dto.Aisle) ? null : dto.Aisle.Trim(),
            Rack = string.IsNullOrWhiteSpace(dto.Rack) ? null : dto.Rack.Trim(),
            Shelf = string.IsNullOrWhiteSpace(dto.Shelf) ? null : dto.Shelf.Trim(),
            Position = string.IsNullOrWhiteSpace(dto.Position) ? null : dto.Position.Trim(),
            Side = dto.Side,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = currentUserName
        };

        try
        {
            await _dbContext.PickingLocations.AddAsync(pickingLocation, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Yeni toplama noktası oluşturuldu: {Code} ({Id}) - Depo: {WarehouseId}",
                pickingLocation.LocationCode, pickingLocation.Id, dto.WarehouseId);

            return ServiceResult<Guid>.Success(pickingLocation.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Toplama noktası kaydedilirken veritabanı kısıt hatası oluştu: {Code}", normalizedCode);
            return ServiceResult<Guid>.Failure("Toplama noktası kaydedilirken veritabanı kısıt hatası oluştu. Adres kodunun benzersiz olduğundan emin olunuz.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Toplama noktası oluşturulurken beklenmeyen bir hata meydana geldi: {Code}", normalizedCode);
            return ServiceResult<Guid>.Failure("Toplama noktası kaydedilirken beklenmeyen bir hata meydana geldi.");
        }
    }

    public async Task<ServiceResult> UpdateAsync(
        UpdatePickingLocationDto dto,
        string? currentUserName = null,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidatePickingLocationInputs(dto.LocationCode, dto.Aisle, dto.Rack, dto.Shelf, dto.Position);
        if (validationErrors.Count > 0)
        {
            return ServiceResult.Failure(validationErrors);
        }

        var location = await _dbContext.PickingLocations
            .Include(l => l.Products)
            .FirstOrDefaultAsync(l => l.Id == dto.Id, cancellationToken);

        if (location == null)
        {
            return ServiceResult.Failure("Güncellenmek istenen toplama noktası bulunamadı.");
        }

        var normalizedCode = dto.LocationCode.Trim();

        // PL-03 — Adres kodu benzersizliği (başka bir nokta ile çakışmamalı)
        var codeExists = await _dbContext.PickingLocations
            .AnyAsync(l => l.Id != dto.Id && l.WarehouseId == dto.WarehouseId && l.LocationCode == normalizedCode, cancellationToken);

        if (codeExists)
        {
            return ServiceResult.Failure($"Bu depoda '{normalizedCode}' adres koduna sahip başka bir toplama noktası mevcuttur.");
        }

        // PL-07 — Pasifleştirme koruması: Aktif ürün bağlıysa pasife alınamaz
        if (location.IsActive && !dto.IsActive)
        {
            var activeProductsCount = location.Products.Count(p => p.IsActive);
            if (activeProductsCount > 0)
            {
                return ServiceResult.Failure(
                    $"Bu toplama noktasında aktif {activeProductsCount} adet ürün bulunmaktadır. Aktif ürünler bağlıyken toplama noktası pasife alınamaz.");
            }
        }

        // Hücre değişikliği varsa doğrula
        if (location.WarehouseCellId != dto.WarehouseCellId)
        {
            var warehouse = await _dbContext.Warehouses
                .Include(w => w.Cells)
                .FirstOrDefaultAsync(w => w.Id == dto.WarehouseId, cancellationToken);

            if (warehouse == null)
            {
                return ServiceResult.Failure("Depo bulunamadı.");
            }

            var cell = warehouse.Cells.FirstOrDefault(c => c.Id == dto.WarehouseCellId);
            if (cell == null)
            {
                return ServiceResult.Failure("Seçilen ızgara hücresi bu depoya ait değildir.");
            }

            if (cell.CellType != WarehouseCellType.StorageRack)
            {
                return ServiceResult.Failure("Toplama noktası yalnızca Depolama Rafı (StorageRack) tipindeki bir hücreye atanabilir.");
            }

            // PL-05 — Erişilebilirlik
            var accessibilityResult = WarehouseAccessibilityValidator.ValidateRackAccessibility(
                cell, warehouse.Cells, warehouse.RowCount, warehouse.ColumnCount);

            if (!accessibilityResult.Succeeded)
            {
                return ServiceResult.Failure(accessibilityResult.ErrorMessage ?? "Seçilen hücreye koridorlardan erişilemiyor.");
            }

            location.WarehouseCellId = dto.WarehouseCellId;
        }

        location.LocationCode = normalizedCode;
        location.Aisle = string.IsNullOrWhiteSpace(dto.Aisle) ? null : dto.Aisle.Trim();
        location.Rack = string.IsNullOrWhiteSpace(dto.Rack) ? null : dto.Rack.Trim();
        location.Shelf = string.IsNullOrWhiteSpace(dto.Shelf) ? null : dto.Shelf.Trim();
        location.Position = string.IsNullOrWhiteSpace(dto.Position) ? null : dto.Position.Trim();
        location.Side = dto.Side;
        location.IsActive = dto.IsActive;
        location.UpdatedAt = DateTime.UtcNow;
        location.UpdatedBy = currentUserName;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Toplama noktası güncellendi: {Code} ({Id})", location.LocationCode, location.Id);
            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Toplama noktası güncellenirken veritabanı kısıt hatası oluştu: {Id}", dto.Id);
            return ServiceResult.Failure("Toplama noktası güncellenirken veritabanı kısıt hatası oluştu.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Toplama noktası güncellenirken hata oluştu: {Id}", dto.Id);
            return ServiceResult.Failure("Toplama noktası güncellenirken beklenmeyen bir hata meydana geldi.");
        }
    }

    public async Task<ServiceResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var location = await _dbContext.PickingLocations
            .Include(l => l.Products)
            .Include(l => l.OrderLines)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (location == null)
        {
            return ServiceResult.Failure("Silinmek istenen toplama noktası bulunamadı.");
        }

        // PL-06 — Silme koruması (aktif ve pasif tüm ilişkili ürünler dahil)
        if (location.Products.Any())
        {
            var activeCount = location.Products.Count(p => p.IsActive);
            var passiveCount = location.Products.Count - activeCount;
            var breakdown = passiveCount > 0
                ? $" ({activeCount} aktif, {passiveCount} pasif)"
                : string.Empty;

            return ServiceResult.Failure(
                $"Bu toplama noktasına bağlı {location.Products.Count} adet ürün{breakdown} bulunmaktadır. İlişkili ürün bulunan toplama noktaları silinemez.");
        }

        if (location.OrderLines.Any())
        {
            return ServiceResult.Failure(
                $"Bu toplama noktası geçmiş {location.OrderLines.Count} adet sipariş kaleminde yer aldığından veri bütünlüğünü korumak adına silinemez.");
        }

        // Operasyon / optimizasyon geçmişi koruması
        var locationIdToken = location.Id.ToString();
        var hasOptimizationHistory = await _dbContext.OptimizationRuns
            .AsNoTracking()
            .AnyAsync(r =>
                r.WarehouseId == location.WarehouseId &&
                (r.InputSnapshotJson.Contains(locationIdToken) ||
                 r.Results.Any(res => res.VisitSequenceJson.Contains(locationIdToken))),
                cancellationToken);

        if (hasOptimizationHistory)
        {
            return ServiceResult.Failure(
                "Bu toplama noktası geçmiş rota optimizasyonu / operasyon kayıtlarında yer aldığından silinemez.");
        }

        try
        {
            _dbContext.PickingLocations.Remove(location);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Toplama noktası başarıyla silindi: {Code} ({Id})", location.LocationCode, location.Id);
            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Toplama noktası silinirken ilişkisel kısıt hatası oluştu: {Id}", id);
            return ServiceResult.Failure("İlişkisel veritabanı kısıtları nedeniyle bu toplama noktası silinemedi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Toplama noktası silinirken beklenmeyen hata oluştu: {Id}", id);
            return ServiceResult.Failure("Toplama noktası silinirken beklenmeyen bir hata meydana geldi.");
        }
    }

    public async Task<ServiceResult> ToggleStatusAsync(
        Guid id,
        string? currentUserName = null,
        CancellationToken cancellationToken = default)
    {
        var location = await _dbContext.PickingLocations
            .Include(l => l.Products)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (location == null)
        {
            return ServiceResult.Failure("Toplama noktası bulunamadı.");
        }

        // PL-07 — Aktif ürün bağlıysa pasifleştirme engellenir
        if (location.IsActive)
        {
            var activeProductsCount = location.Products.Count(p => p.IsActive);
            if (activeProductsCount > 0)
            {
                return ServiceResult.Failure(
                    $"Bu toplama noktasında aktif {activeProductsCount} adet ürün bulunmaktadır. Aktif ürünler bağlıyken toplama noktası pasife alınamaz.");
            }
            location.IsActive = false;
        }
        else
        {
            location.IsActive = true;
        }

        location.UpdatedAt = DateTime.UtcNow;
        location.UpdatedBy = currentUserName;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<IReadOnlyList<PickingLocationLookupDto>> GetLookupAsync(
        Guid warehouseId,
        bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.PickingLocations
            .AsNoTracking()
            .Include(l => l.WarehouseCell)
            .Include(l => l.Products)
            .Where(l => l.WarehouseId == warehouseId);

        if (onlyActive)
        {
            query = query.Where(l => l.IsActive);
        }

        return await query
            .OrderBy(l => l.LocationCode)
            .Select(l => new PickingLocationLookupDto
            {
                Id = l.Id,
                WarehouseId = l.WarehouseId,
                LocationCode = l.LocationCode,
                CellCoordinateText = $"Satır {l.WarehouseCell.Row}, Sütun {l.WarehouseCell.Column}",
                Aisle = l.Aisle,
                Rack = l.Rack,
                Shelf = l.Shelf,
                Side = l.Side,
                IsActive = l.IsActive,
                ProductCount = l.Products.Count
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EligibleRackCellDto>> GetEligibleRackCellsAsync(
        Guid warehouseId,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await _dbContext.Warehouses
            .AsNoTracking()
            .Include(w => w.Cells)
                .ThenInclude(c => c.PickingLocations)
            .FirstOrDefaultAsync(w => w.Id == warehouseId, cancellationToken);

        if (warehouse == null)
            return Array.Empty<EligibleRackCellDto>();

        var allCells = warehouse.Cells.ToList();
        var rackCells = allCells
            .Where(c => c.CellType == WarehouseCellType.StorageRack)
            .OrderBy(c => c.Row)
            .ThenBy(c => c.Column)
            .ToList();

        var eligibleList = new List<EligibleRackCellDto>();

        foreach (var cell in rackCells)
        {
            var accessibility = WarehouseAccessibilityValidator.ValidateRackAccessibility(
                cell, allCells, warehouse.RowCount, warehouse.ColumnCount);

            eligibleList.Add(new EligibleRackCellDto
            {
                CellId = cell.Id,
                Row = cell.Row,
                Column = cell.Column,
                AisleNumber = cell.AisleNumber,
                ExistingLocationCount = cell.PickingLocations.Count,
                IsAccessibleFromDepot = accessibility.Succeeded
            });
        }

        return eligibleList;
    }

    private static List<string> ValidatePickingLocationInputs(
        string locationCode,
        string? aisle,
        string? rack,
        string? shelf,
        string? position)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(locationCode))
            errors.Add("Adres/Lokasyon kodu zorunludur.");
        else if (locationCode.Trim().Length > 50)
            errors.Add("Adres kodu en fazla 50 karakter olabilir.");

        if (!string.IsNullOrWhiteSpace(aisle) && aisle.Trim().Length > 20)
            errors.Add("Koridor kodu en fazla 20 karakter olabilir.");

        if (!string.IsNullOrWhiteSpace(rack) && rack.Trim().Length > 20)
            errors.Add("Raf kodu en fazla 20 karakter olabilir.");

        if (!string.IsNullOrWhiteSpace(shelf) && shelf.Trim().Length > 20)
            errors.Add("Kat kodu en fazla 20 karakter olabilir.");

        if (!string.IsNullOrWhiteSpace(position) && position.Trim().Length > 20)
            errors.Add("Pozisyon kodu en fazla 20 karakter olabilir.");

        return errors;
    }
}
