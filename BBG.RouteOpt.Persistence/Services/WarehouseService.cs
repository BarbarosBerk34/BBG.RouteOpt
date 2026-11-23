using BBG.RouteOpt.Application.Common;
using BBG.RouteOpt.Application.Warehouses;
using BBG.RouteOpt.Application.WarehouseLayouts;
using BBG.RouteOpt.Domain.Entities;
using BBG.RouteOpt.Domain.Enums;
using BBG.RouteOpt.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BBG.RouteOpt.Persistence.Services;

/// <summary>
/// Depo yönetimi CRUD ve veri erişim servisi.
/// Tüm EF Core sorguları ve iş kuralları bu servis içinde yürütülür.
/// </summary>
public class WarehouseService : IWarehouseService
{
    private readonly RouteOptDbContext _dbContext;
    private readonly ILogger<WarehouseService> _logger;

    public WarehouseService(RouteOptDbContext dbContext, ILogger<WarehouseService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IReadOnlyList<WarehouseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var warehouses = await _dbContext.Warehouses
            .AsNoTracking()
            .Include(w => w.WarehouseTemplate)
            .OrderBy(w => w.Code)
            .Select(w => new WarehouseDto
            {
                Id = w.Id,
                WarehouseTemplateId = w.WarehouseTemplateId,
                TemplateName = w.WarehouseTemplate != null ? w.WarehouseTemplate.Name : null,
                Code = w.Code,
                Name = w.Name,
                Description = w.Description,
                RowCount = w.RowCount,
                ColumnCount = w.ColumnCount,
                Width = w.Width,
                Length = w.Length,
                IsActive = w.IsActive,
                ConfiguredCellCount = w.Cells.Count,
                PickingLocationCount = w.PickingLocations.Count,
                ProductCount = w.Products.Count,
                OrderCount = w.Orders.Count,
                OptimizationRunCount = w.OptimizationRuns.Count,
                ExperimentScenarioCount = w.ExperimentScenarios.Count,
                HasDepot = w.Cells.Any(c => c.CellType == WarehouseCellType.Depot),
                CreatedAt = w.CreatedAt,
                UpdatedAt = w.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return warehouses;
    }

    public async Task<WarehouseDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var warehouse = await _dbContext.Warehouses
            .AsNoTracking()
            .Include(w => w.WarehouseTemplate)
            .Include(w => w.Cells)
                .ThenInclude(c => c.PickingLocations)
            .Include(w => w.PickingLocations)
            .Include(w => w.Products)
            .Include(w => w.Orders)
            .Include(w => w.OptimizationRuns)
            .Include(w => w.ExperimentScenarios)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

        if (warehouse == null)
            return null;

        var depotCell = warehouse.Cells.FirstOrDefault(c => c.CellType == WarehouseCellType.Depot);

        var dto = new WarehouseDetailDto
        {
            Id = warehouse.Id,
            WarehouseTemplateId = warehouse.WarehouseTemplateId,
            TemplateName = warehouse.WarehouseTemplate?.Name,
            Code = warehouse.Code,
            Name = warehouse.Name,
            Description = warehouse.Description,
            RowCount = warehouse.RowCount,
            ColumnCount = warehouse.ColumnCount,
            Width = warehouse.Width,
            Length = warehouse.Length,
            IsActive = warehouse.IsActive,
            ConfiguredCellCount = warehouse.Cells.Count,
            PickingLocationCount = warehouse.PickingLocations.Count,
            ProductCount = warehouse.Products.Count,
            OrderCount = warehouse.Orders.Count,
            OptimizationRunCount = warehouse.OptimizationRuns.Count,
            ExperimentScenarioCount = warehouse.ExperimentScenarios.Count,
            HasDepot = depotCell != null,
            DepotCoordinateText = depotCell != null ? $"Satır {depotCell.Row}, Sütun {depotCell.Column}" : "Tanımlanmamış",
            WalkwayCount = warehouse.Cells.Count(c => c.CellType == WarehouseCellType.Walkway),
            StorageRackCount = warehouse.Cells.Count(c => c.CellType == WarehouseCellType.StorageRack),
            ObstacleCount = warehouse.Cells.Count(c => c.CellType == WarehouseCellType.Obstacle),
            DepotCount = warehouse.Cells.Count(c => c.CellType == WarehouseCellType.Depot),
            PackingStationCount = warehouse.Cells.Count(c => c.CellType == WarehouseCellType.PackingStation),
            CreatedAt = warehouse.CreatedAt,
            UpdatedAt = warehouse.UpdatedAt,
            Cells = warehouse.Cells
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
                .ToList()
        };

        return dto;
    }

    public async Task<WarehouseDto?> GetSummaryByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var warehouse = await _dbContext.Warehouses
            .AsNoTracking()
            .Include(w => w.WarehouseTemplate)
            .Where(w => w.Id == id)
            .Select(w => new WarehouseDto
            {
                Id = w.Id,
                WarehouseTemplateId = w.WarehouseTemplateId,
                TemplateName = w.WarehouseTemplate != null ? w.WarehouseTemplate.Name : null,
                Code = w.Code,
                Name = w.Name,
                Description = w.Description,
                RowCount = w.RowCount,
                ColumnCount = w.ColumnCount,
                Width = w.Width,
                Length = w.Length,
                IsActive = w.IsActive,
                ConfiguredCellCount = w.Cells.Count,
                PickingLocationCount = w.PickingLocations.Count,
                ProductCount = w.Products.Count,
                OrderCount = w.Orders.Count,
                OptimizationRunCount = w.OptimizationRuns.Count,
                ExperimentScenarioCount = w.ExperimentScenarios.Count,
                HasDepot = w.Cells.Any(c => c.CellType == WarehouseCellType.Depot),
                CreatedAt = w.CreatedAt,
                UpdatedAt = w.UpdatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        return warehouse;
    }

    public async Task<ServiceResult<Guid>> CreateAsync(
        CreateWarehouseDto dto,
        string? currentUserName = null,
        CancellationToken cancellationToken = default)
    {
        // 1. Sunucu tarafı alan doğrulamaları
        var validationErrors = ValidateWarehouseInputs(dto.Code, dto.Name, dto.Description, dto.RowCount, dto.ColumnCount, dto.Width, dto.Length);
        if (validationErrors.Count > 0)
        {
            return ServiceResult<Guid>.Failure(validationErrors);
        }

        var normalizedCode = dto.Code.Trim();

        // 2. Benzersiz Depo Kodu kuralı
        var codeExists = await _dbContext.Warehouses
            .AnyAsync(w => w.Code == normalizedCode, cancellationToken);

        if (codeExists)
        {
            return ServiceResult<Guid>.Failure($"'{normalizedCode}' depo kodu zaten kullanılmaktadır. Depo kodu benzersiz olmalıdır.");
        }

        // 3. Şablon geçerliliği kontrolü (eğer seçilmişse)
        if (dto.WarehouseTemplateId.HasValue)
        {
            var templateExists = await _dbContext.WarehouseTemplates
                .AnyAsync(t => t.Id == dto.WarehouseTemplateId.Value, cancellationToken);
            if (!templateExists)
            {
                return ServiceResult<Guid>.Failure("Seçilen depo şablonu sistemde bulunamadı.");
            }
        }

        var warehouse = new Warehouse
        {
            Code = normalizedCode,
            Name = dto.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            RowCount = dto.RowCount,
            ColumnCount = dto.ColumnCount,
            Width = dto.Width,
            Length = dto.Length,
            IsActive = dto.IsActive,
            WarehouseTemplateId = dto.WarehouseTemplateId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = currentUserName
        };

        // 4. Varsayılan ızgara hücrelerinin üretilmesi (İstenmişse)
        if (dto.InitializeDefaultGrid)
        {
            var cellWidth = warehouse.Width / warehouse.ColumnCount;
            var cellLength = warehouse.Length / warehouse.RowCount;

            for (var r = 0; r < warehouse.RowCount; r++)
            {
                for (var c = 0; c < warehouse.ColumnCount; c++)
                {
                    // Kural: (0, 0) başlangıçta tek Depot olarak işaretlenir, diğer hücreler Walkway başlar
                    var isDepot = r == 0 && c == 0;
                    var cell = new WarehouseCell
                    {
                        WarehouseId = warehouse.Id,
                        Row = r,
                        Column = c,
                        CellType = isDepot ? WarehouseCellType.Depot : WarehouseCellType.Walkway,
                        XCoordinate = Math.Round((c + 0.5) * cellWidth, 2),
                        YCoordinate = Math.Round((r + 0.5) * cellLength, 2),
                        IsAccessible = true,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = currentUserName
                    };
                    warehouse.Cells.Add(cell);
                }
            }
        }

        try
        {
            await _dbContext.Warehouses.AddAsync(warehouse, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Yeni depo oluşturuldu: {WarehouseCode} ({WarehouseId}) - Kullanıcı: {User}",
                warehouse.Code, warehouse.Id, currentUserName ?? "Anonim");

            return ServiceResult<Guid>.Success(warehouse.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Depo oluşturulurken veritabanı hatası meydana geldi. Kod: {Code}", normalizedCode);
            return ServiceResult<Guid>.Failure("Depo kaydedilirken bir veritabanı kısıt hatası oluştu. Depo kodunun benzersiz olduğundan emin olunuz.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Depo oluşturulurken beklenmeyen bir hata meydana geldi. Kod: {Code}", normalizedCode);
            return ServiceResult<Guid>.Failure("Depo oluşturulurken beklenmeyen bir hata meydana geldi.");
        }
    }

    public async Task<ServiceResult> UpdateAsync(
        UpdateWarehouseDto dto,
        string? currentUserName = null,
        CancellationToken cancellationToken = default)
    {
        // 1. Sunucu tarafı alan doğrulamaları
        var validationErrors = ValidateWarehouseInputs(dto.Code, dto.Name, dto.Description, dto.RowCount, dto.ColumnCount, dto.Width, dto.Length);
        if (validationErrors.Count > 0)
        {
            return ServiceResult.Failure(validationErrors);
        }

        var warehouse = await _dbContext.Warehouses
            .Include(w => w.Cells)
                .ThenInclude(c => c.PickingLocations)
            .FirstOrDefaultAsync(w => w.Id == dto.Id, cancellationToken);

        if (warehouse == null)
        {
            return ServiceResult.Failure("Güncellenmek istenen depo bulunamadı.");
        }

        var normalizedCode = dto.Code.Trim();

        // 2. Benzersiz kod kontrolü (farklı bir depo ile çakışma olmamalı)
        var codeExists = await _dbContext.Warehouses
            .AnyAsync(w => w.Id != dto.Id && w.Code == normalizedCode, cancellationToken);

        if (codeExists)
        {
            return ServiceResult.Failure($"'{normalizedCode}' depo kodu başka bir depo tarafından kullanılmaktadır. Depo kodu benzersiz olmalıdır.");
        }

        // 3. Şablon geçerliliği kontrolü
        if (dto.WarehouseTemplateId.HasValue)
        {
            var templateExists = await _dbContext.WarehouseTemplates
                .AnyAsync(t => t.Id == dto.WarehouseTemplateId.Value, cancellationToken);
            if (!templateExists)
            {
                return ServiceResult.Failure("Seçilen depo şablonu sistemde bulunamadı.");
            }
        }

        // 4. Boyut küçültme kontrolü: Dışarıda kalacak hücrelerde toplama noktası var mı?
        if (dto.RowCount < warehouse.RowCount || dto.ColumnCount < warehouse.ColumnCount)
        {
            var orphanedCellsWithPicking = warehouse.Cells
                .Where(c => (c.Row >= dto.RowCount || c.Column >= dto.ColumnCount) && c.PickingLocations.Any())
                .ToList();

            if (orphanedCellsWithPicking.Any())
            {
                return ServiceResult.Failure(
                    $"Depo boyutları küçültülemez. Yeni sınırların ({dto.RowCount}x{dto.ColumnCount}) dışında kalan {orphanedCellsWithPicking.Count} adet hücrede aktif toplama noktası tanımlıdır.");
            }
        }

        var dimensionsChanged = warehouse.RowCount != dto.RowCount ||
                                warehouse.ColumnCount != dto.ColumnCount ||
                                Math.Abs(warehouse.Width - dto.Width) > 0.001 ||
                                Math.Abs(warehouse.Length - dto.Length) > 0.001;

        warehouse.Code = normalizedCode;
        warehouse.Name = dto.Name.Trim();
        warehouse.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        warehouse.RowCount = dto.RowCount;
        warehouse.ColumnCount = dto.ColumnCount;
        warehouse.Width = dto.Width;
        warehouse.Length = dto.Length;
        warehouse.IsActive = dto.IsActive;
        warehouse.WarehouseTemplateId = dto.WarehouseTemplateId;
        warehouse.UpdatedAt = DateTime.UtcNow;
        warehouse.UpdatedBy = currentUserName;

        // Boyut veya metrik ölçüler değiştiyse koordinatları yeniden hesapla
        if (dimensionsChanged && warehouse.Cells.Count > 0)
        {
            var cellWidth = warehouse.Width / warehouse.ColumnCount;
            var cellLength = warehouse.Length / warehouse.RowCount;

            // Yeni sınırların dışında kalan (ve üzerinde picking location olmayan) hücreleri temizle
            var cellsToRemove = warehouse.Cells
                .Where(c => c.Row >= warehouse.RowCount || c.Column >= warehouse.ColumnCount)
                .ToList();

            foreach (var cell in cellsToRemove)
            {
                _dbContext.WarehouseCells.Remove(cell);
            }

            // Sınır içindeki hücrelerin metrik koordinatlarını güncelle
            foreach (var cell in warehouse.Cells.Where(c => c.Row < warehouse.RowCount && c.Column < warehouse.ColumnCount))
            {
                cell.XCoordinate = Math.Round((cell.Column + 0.5) * cellWidth, 2);
                cell.YCoordinate = Math.Round((cell.Row + 0.5) * cellLength, 2);
            }
        }

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Depo bilgileri güncellendi: {WarehouseCode} ({WarehouseId}) - Kullanıcı: {User}",
                warehouse.Code, warehouse.Id, currentUserName ?? "Anonim");

            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Depo güncellenirken veritabanı kısıt hatası oluştu. Id: {Id}", dto.Id);
            return ServiceResult.Failure("Depo güncellenirken bir veritabanı kısıt hatası oluştu. Bilgileri kontrol edip tekrar deneyiniz.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Depo güncellenirken beklenmeyen bir hata meydana geldi. Id: {Id}", dto.Id);
            return ServiceResult.Failure("Depo güncellenirken beklenmeyen bir hata meydana geldi.");
        }
    }

    public async Task<ServiceResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var warehouse = await _dbContext.Warehouses
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

        if (warehouse == null)
        {
            return ServiceResult.Failure("Silinmek istenen depo bulunamadı.");
        }

        // Kural: DeleteBehavior.Restrict ilişkilerini koru ve iş kuralı seviyesinde açıkça kontrol et
        var hasPickingLocations = await _dbContext.PickingLocations.AnyAsync(l => l.WarehouseId == id, cancellationToken);
        var hasProducts = await _dbContext.Products.AnyAsync(p => p.WarehouseId == id, cancellationToken);
        var hasOrders = await _dbContext.Orders.AnyAsync(o => o.WarehouseId == id, cancellationToken);
        var hasOptimizationRuns = await _dbContext.OptimizationRuns.AnyAsync(r => r.WarehouseId == id, cancellationToken);
        var hasExperimentScenarios = await _dbContext.ExperimentScenarios.AnyAsync(s => s.WarehouseId == id, cancellationToken);

        var blockingReasons = new List<string>();
        if (hasPickingLocations) blockingReasons.Add("toplama noktası");
        if (hasProducts) blockingReasons.Add("ürün");
        if (hasOrders) blockingReasons.Add("sipariş");
        if (hasOptimizationRuns) blockingReasons.Add("optimizasyon geçmişi");
        if (hasExperimentScenarios) blockingReasons.Add("deney senaryosu");

        if (blockingReasons.Count > 0)
        {
            var reasonsText = string.Join(", ", blockingReasons);
            _logger.LogWarning("Depo silme engellendi: {WarehouseCode} ({WarehouseId}). İlişkili kayıtlar: {Reasons}",
                warehouse.Code, warehouse.Id, reasonsText);

            return ServiceResult.Failure(
                $"Bu depoya ait ilişkili {reasonsText} kayıtları bulunmaktadır. Veri bütünlüğünü korumak adına depo silinemez.");
        }

        try
        {
            _dbContext.Warehouses.Remove(warehouse);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Depo başarıyla silindi: {WarehouseCode} ({WarehouseId})", warehouse.Code, warehouse.Id);
            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Depo silinirken veritabanı kısıt hatası oluştu. Id: {Id}", id);
            return ServiceResult.Failure("İlişkisel veritabanı kısıtları nedeniyle depo silinemedi. Bağlı kayıtları kontrol ediniz.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Depo silinirken beklenmeyen bir hata meydana geldi. Id: {Id}", id);
            return ServiceResult.Failure("Depo silinirken beklenmeyen bir hata meydana geldi.");
        }
    }

    public async Task<IReadOnlyList<WarehouseTemplateLookupDto>> GetTemplatesLookupAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.WarehouseTemplates
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.Name)
            .Select(t => new WarehouseTemplateLookupDto
            {
                Id = t.Id,
                Code = t.Code,
                Name = t.Name,
                RowCount = t.RowCount,
                ColumnCount = t.ColumnCount,
                CellWidth = t.CellWidth,
                CellLength = t.CellLength,
                AisleWidth = t.AisleWidth
            })
            .ToListAsync(cancellationToken);
    }

    private static List<string> ValidateWarehouseInputs(
        string code,
        string name,
        string? description,
        int rowCount,
        int columnCount,
        double width,
        double length)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(code))
            errors.Add("Depo kodu zorunludur.");
        else if (code.Trim().Length > 50)
            errors.Add("Depo kodu en fazla 50 karakter olabilir.");

        if (string.IsNullOrWhiteSpace(name))
            errors.Add("Depo adı zorunludur.");
        else if (name.Trim().Length > 150)
            errors.Add("Depo adı en fazla 150 karakter olabilir.");

        if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > 500)
            errors.Add("Açıklama en fazla 500 karakter olabilir.");

        if (rowCount <= 0)
            errors.Add("Satır sayısı (RowCount) 0'dan büyük pozitif bir tam sayı olmalıdır.");
        else if (rowCount > 200)
            errors.Add("Satır sayısı en fazla 200 olabilir.");

        if (columnCount <= 0)
            errors.Add("Sütun sayısı (ColumnCount) 0'dan büyük pozitif bir tam sayı olmalıdır.");
        else if (columnCount > 200)
            errors.Add("Sütun sayısı en fazla 200 olabilir.");

        if (width <= 0)
            errors.Add("Depo genişliği (Width) 0'dan büyük pozitif bir sayı olmalıdır.");

        if (length <= 0)
            errors.Add("Depo uzunluğu (Length) 0'dan büyük pozitif bir sayı olmalıdır.");

        return errors;
    }
}
