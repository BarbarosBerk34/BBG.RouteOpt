using BBG.RouteOpt.Application.Common;
using BBG.RouteOpt.Application.Products;
using BBG.RouteOpt.Domain.Entities;
using BBG.RouteOpt.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BBG.RouteOpt.Persistence.Services;

/// <summary>
/// Ürün yönetimi (SKU) CRUD ve iş kuralları servisi.
/// </summary>
public class ProductService : IProductService
{
    private readonly RouteOptDbContext _dbContext;
    private readonly ILogger<ProductService> _logger;

    public ProductService(RouteOptDbContext dbContext, ILogger<ProductService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(
        ProductFilterDto? filter = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Products
            .AsNoTracking()
            .Include(p => p.Warehouse)
            .Include(p => p.PickingLocation)
                .ThenInclude(l => l.WarehouseCell)
            .Include(p => p.OrderLines)
            .AsQueryable();

        if (filter != null)
        {
            if (filter.WarehouseId.HasValue && filter.WarehouseId.Value != Guid.Empty)
            {
                query = query.Where(p => p.WarehouseId == filter.WarehouseId.Value);
            }

            if (filter.PickingLocationId.HasValue && filter.PickingLocationId.Value != Guid.Empty)
            {
                query = query.Where(p => p.PickingLocationId == filter.PickingLocationId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Category))
            {
                query = query.Where(p => p.Category == filter.Category.Trim());
            }

            if (filter.IsActive.HasValue)
            {
                query = query.Where(p => p.IsActive == filter.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var search = filter.SearchTerm.Trim();
                query = query.Where(p => p.Sku.Contains(search) || p.Name.Contains(search));
            }
        }

        var products = await query
            .OrderBy(p => p.Warehouse.Code)
            .ThenBy(p => p.Sku)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                WarehouseId = p.WarehouseId,
                WarehouseCode = p.Warehouse.Code,
                WarehouseName = p.Warehouse.Name,
                PickingLocationId = p.PickingLocationId,
                LocationCode = p.PickingLocation.LocationCode,
                CellRow = p.PickingLocation.WarehouseCell.Row,
                CellColumn = p.PickingLocation.WarehouseCell.Column,
                CellCoordinateText = $"Satır {p.PickingLocation.WarehouseCell.Row}, Sütun {p.PickingLocation.WarehouseCell.Column}",
                IsLocationActive = p.PickingLocation.IsActive,
                Sku = p.Sku,
                Name = p.Name,
                Barcode = p.Barcode,
                Description = p.Description,
                Category = p.Category,
                Weight = p.Weight,
                Volume = p.Volume,
                Width = p.Width,
                Height = p.Height,
                Depth = p.Depth,
                IsActive = p.IsActive,
                OrderLineCount = p.OrderLines.Count,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return products;
    }

    public async Task<ProductDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products
            .AsNoTracking()
            .Include(p => p.Warehouse)
            .Include(p => p.PickingLocation)
                .ThenInclude(l => l.WarehouseCell)
            .Include(p => p.OrderLines)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product == null)
            return null;

        var loc = product.PickingLocation;
        var cell = loc.WarehouseCell;

        return new ProductDetailDto
        {
            Id = product.Id,
            WarehouseId = product.WarehouseId,
            WarehouseCode = product.Warehouse.Code,
            WarehouseName = product.Warehouse.Name,
            PickingLocationId = product.PickingLocationId,
            LocationCode = loc.LocationCode,
            CellCoordinateText = $"Satır {cell.Row}, Sütun {cell.Column}",
            IsLocationActive = loc.IsActive,
            Aisle = loc.Aisle,
            Rack = loc.Rack,
            Shelf = loc.Shelf,
            Position = loc.Position,
            Side = loc.Side,
            CellRow = cell.Row,
            CellColumn = cell.Column,
            XCoordinate = cell.XCoordinate,
            YCoordinate = cell.YCoordinate,
            Sku = product.Sku,
            Name = product.Name,
            Barcode = product.Barcode,
            Description = product.Description,
            Category = product.Category,
            Weight = product.Weight,
            Volume = product.Volume,
            Width = product.Width,
            Height = product.Height,
            Depth = product.Depth,
            IsActive = product.IsActive,
            OrderLineCount = product.OrderLines.Count,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    public async Task<ServiceResult<Guid>> CreateAsync(
        CreateProductDto dto,
        string? currentUserName = null,
        CancellationToken cancellationToken = default)
    {
        // 1. Alan ve sayısal sınır doğrulamaları
        var validationErrors = ValidateProductInputs(dto.Sku, dto.Name, dto.Barcode, dto.Description, dto.Category,
            dto.Weight, dto.Volume, dto.Width, dto.Height, dto.Depth);
        if (validationErrors.Count > 0)
        {
            return ServiceResult<Guid>.Failure(validationErrors);
        }

        var normalizedSku = dto.Sku.Trim();

        // PR-01 — Aynı depoda SKU benzersizliği
        var skuExists = await _dbContext.Products
            .AnyAsync(p => p.WarehouseId == dto.WarehouseId && p.Sku == normalizedSku, cancellationToken);

        if (skuExists)
        {
            return ServiceResult<Guid>.Failure($"Bu depoda '{normalizedSku}' SKU koduna sahip bir ürün zaten mevcuttur.");
        }

        // PR-02 & PR-03 — Toplama noktası ve Depo eşleşmesi
        var location = await _dbContext.PickingLocations
            .Include(l => l.WarehouseCell)
            .FirstOrDefaultAsync(l => l.Id == dto.PickingLocationId, cancellationToken);

        if (location == null)
        {
            return ServiceResult<Guid>.Failure("Seçilen toplama noktası bulunamadı.");
        }

        if (location.WarehouseId != dto.WarehouseId)
        {
            return ServiceResult<Guid>.Failure("Seçilen toplama noktası ürünün ait olduğu depoya ait değildir (Depo eşleşmezliği).");
        }

        // PR-04 & PR-09 — Aktif toplama noktası kontrolü
        if (dto.IsActive && !location.IsActive)
        {
            return ServiceResult<Guid>.Failure("Aktif bir ürün pasif durumdaki bir toplama noktasına atanamaz. Toplama noktasını aktifleştiriniz veya aktif bir nokta seçiniz.");
        }

        var product = new Product
        {
            WarehouseId = dto.WarehouseId,
            PickingLocationId = dto.PickingLocationId,
            Sku = normalizedSku,
            Name = dto.Name.Trim(),
            Barcode = string.IsNullOrWhiteSpace(dto.Barcode) ? null : dto.Barcode.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Category = string.IsNullOrWhiteSpace(dto.Category) ? null : dto.Category.Trim(),
            Weight = dto.Weight,
            Volume = dto.Volume,
            Width = dto.Width,
            Height = dto.Height,
            Depth = dto.Depth,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = currentUserName
        };

        try
        {
            await _dbContext.Products.AddAsync(product, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Yeni ürün oluşturuldu: {Sku} ({Id}) - Depo: {WarehouseId}, Lokasyon: {LocId}",
                product.Sku, product.Id, dto.WarehouseId, dto.PickingLocationId);

            return ServiceResult<Guid>.Success(product.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ürün kaydedilirken veritabanı kısıt hatası oluştu: {Sku}", normalizedSku);
            return ServiceResult<Guid>.Failure("Ürün kaydedilirken veritabanı kısıt hatası oluştu. SKU kodunun depo bazında tekil olduğundan emin olunuz.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ürün oluşturulurken beklenmeyen bir hata oluştu: {Sku}", normalizedSku);
            return ServiceResult<Guid>.Failure("Ürün oluşturulurken beklenmeyen bir hata meydana geldi.");
        }
    }

    public async Task<ServiceResult> UpdateAsync(
        UpdateProductDto dto,
        string? currentUserName = null,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateProductInputs(dto.Sku, dto.Name, dto.Barcode, dto.Description, dto.Category,
            dto.Weight, dto.Volume, dto.Width, dto.Height, dto.Depth);
        if (validationErrors.Count > 0)
        {
            return ServiceResult.Failure(validationErrors);
        }

        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == dto.Id, cancellationToken);

        if (product == null)
        {
            return ServiceResult.Failure("Güncellenmek istenen ürün bulunamadı.");
        }

        var normalizedSku = dto.Sku.Trim();

        // PR-01 — Aynı depoda SKU benzersizliği (başka ürünle çakışmamalı)
        var skuExists = await _dbContext.Products
            .AnyAsync(p => p.Id != dto.Id && p.WarehouseId == dto.WarehouseId && p.Sku == normalizedSku, cancellationToken);

        if (skuExists)
        {
            return ServiceResult.Failure($"Bu depoda '{normalizedSku}' SKU koduna sahip başka bir ürün mevcuttur.");
        }

        // PR-03 — Toplama noktası ve Depo eşleşmesi
        var location = await _dbContext.PickingLocations
            .FirstOrDefaultAsync(l => l.Id == dto.PickingLocationId, cancellationToken);

        if (location == null)
        {
            return ServiceResult.Failure("Seçilen toplama noktası bulunamadı.");
        }

        if (location.WarehouseId != dto.WarehouseId)
        {
            return ServiceResult.Failure("Seçilen toplama noktası ürünün bağlı olduğu depoyla eşleşmemektedir.");
        }

        // PR-04 & PR-09 — Aktiflik tutarlılığı
        if (dto.IsActive && !location.IsActive)
        {
            return ServiceResult.Failure("Aktif bir ürün pasif durumdaki bir toplama noktasına atanamaz.");
        }

        // PR-08 — Ürünün toplama noktası güncellendiğinde geçmiş OrderLine kayıtları değiştirilmez;
        // Sipariş satırlarındaki PickingLocationId anlık dondurulmuş durumunu korur.
        if (product.PickingLocationId != dto.PickingLocationId)
        {
            _logger.LogInformation("Ürün toplama noktası değiştirildi: {Sku} ({Id}). Eski: {OldLoc}, Yeni: {NewLoc}",
                product.Sku, product.Id, product.PickingLocationId, dto.PickingLocationId);
        }

        product.PickingLocationId = dto.PickingLocationId;
        product.Sku = normalizedSku;
        product.Name = dto.Name.Trim();
        product.Barcode = string.IsNullOrWhiteSpace(dto.Barcode) ? null : dto.Barcode.Trim();
        product.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        product.Category = string.IsNullOrWhiteSpace(dto.Category) ? null : dto.Category.Trim();
        product.Weight = dto.Weight;
        product.Volume = dto.Volume;
        product.Width = dto.Width;
        product.Height = dto.Height;
        product.Depth = dto.Depth;
        product.IsActive = dto.IsActive;
        product.UpdatedAt = DateTime.UtcNow;
        product.UpdatedBy = currentUserName;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ürün güncellenirken veritabanı kısıt hatası oluştu: {Id}", dto.Id);
            return ServiceResult.Failure("Ürün güncellenirken veritabanı kısıt hatası oluştu.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ürün güncellenirken beklenmeyen bir hata oluştu: {Id}", dto.Id);
            return ServiceResult.Failure("Ürün güncellenirken beklenmeyen bir hata meydana geldi.");
        }
    }

    public async Task<ServiceResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products
            .Include(p => p.OrderLines)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product == null)
        {
            return ServiceResult.Failure("Silinmek istenen ürün bulunamadı.");
        }

        // PR-07 — Geçmiş sipariş koruması: OrderLine kayıtlarında kullanılan ürünler silinemez
        if (product.OrderLines.Any())
        {
            return ServiceResult.Failure(
                $"Bu ürün geçmiş {product.OrderLines.Count} adet sipariş kaleminde yer aldığından veri bütünlüğünü korumak adına fiziksel olarak silinemez. Bunun yerine ürünü pasife alabilirsiniz.");
        }

        // Operasyon / optimizasyon geçmişi koruması
        var productIdToken = product.Id.ToString();
        var hasOptimizationHistory = await _dbContext.OptimizationRuns
            .AsNoTracking()
            .AnyAsync(r =>
                r.WarehouseId == product.WarehouseId &&
                (r.InputSnapshotJson.Contains(productIdToken) ||
                 r.Results.Any(res => res.VisitSequenceJson.Contains(productIdToken))),
                cancellationToken);

        if (hasOptimizationHistory)
        {
            return ServiceResult.Failure(
                "Bu ürün geçmiş rota optimizasyonu / operasyon kayıtlarında yer aldığından silinemez. Bunun yerine ürünü pasife alabilirsiniz.");
        }

        try
        {
            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Ürün başarıyla silindi: {Sku} ({Id})", product.Sku, product.Id);
            return ServiceResult.Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ürün silinirken ilişkisel kısıt hatası oluştu: {Id}", id);
            return ServiceResult.Failure("İlişkisel veritabanı kısıtları nedeniyle bu ürün silinemedi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ürün silinirken beklenmeyen hata oluştu: {Id}", id);
            return ServiceResult.Failure("Ürün silinirken beklenmeyen bir hata meydana geldi.");
        }
    }

    public async Task<ServiceResult> ToggleStatusAsync(
        Guid id,
        string? currentUserName = null,
        CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.Products
            .Include(p => p.PickingLocation)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product == null)
        {
            return ServiceResult.Failure("Ürün bulunamadı.");
        }

        // PR-09 — Pasif toplama noktasına bağlı ürün aktif hale getirilemez
        if (!product.IsActive)
        {
            if (!product.PickingLocation.IsActive)
            {
                return ServiceResult.Failure(
                    "Bu ürünün bağlı olduğu toplama noktası pasif durumdadır. Önce toplama noktasını aktifleştiriniz.");
            }
            product.IsActive = true;
        }
        else
        {
            product.IsActive = false;
        }

        product.UpdatedAt = DateTime.UtcNow;
        product.UpdatedBy = currentUserName;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(
        Guid? warehouseId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Products.AsNoTracking().AsQueryable();

        if (warehouseId.HasValue && warehouseId.Value != Guid.Empty)
        {
            query = query.Where(p => p.WarehouseId == warehouseId.Value);
        }

        return await query
            .Where(p => !string.IsNullOrEmpty(p.Category))
            .Select(p => p.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);
    }

    private static List<string> ValidateProductInputs(
        string sku,
        string name,
        string? barcode,
        string? description,
        string? category,
        double weight,
        double volume,
        double width,
        double height,
        double depth)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(sku))
            errors.Add("Ürün SKU kodu zorunludur.");
        else if (sku.Trim().Length > 50)
            errors.Add("SKU kodu en fazla 50 karakter olabilir.");

        if (string.IsNullOrWhiteSpace(name))
            errors.Add("Ürün adı zorunludur.");
        else if (name.Trim().Length > 150)
            errors.Add("Ürün adı en fazla 150 karakter olabilir.");

        if (!string.IsNullOrWhiteSpace(barcode) && barcode.Trim().Length > 50)
            errors.Add("Barkod en fazla 50 karakter olabilir.");

        if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > 500)
            errors.Add("Açıklama en fazla 500 karakter olabilir.");

        if (!string.IsNullOrWhiteSpace(category) && category.Trim().Length > 100)
            errors.Add("Kategori en fazla 100 karakter olabilir.");

        // PR-06 — Sayısal sınırlar (negatif olamaz)
        if (weight < 0)
            errors.Add("Ağırlık (Weight) negatif olamaz.");

        if (volume < 0)
            errors.Add("Hacim (Volume) negatif olamaz.");

        if (width < 0)
            errors.Add("Genişlik (Width) negatif olamaz.");

        if (height < 0)
            errors.Add("Yükseklik (Height) negatif olamaz.");

        if (depth < 0)
            errors.Add("Derinlik (Depth) negatif olamaz.");

        return errors;
    }
}
