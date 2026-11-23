using BBG.RouteOpt.Application.Common;
using BBG.RouteOpt.Application.Orders;
using BBG.RouteOpt.Application.WarehouseLayouts;
using BBG.RouteOpt.Domain.Entities;
using BBG.RouteOpt.Domain.Enums;
using BBG.RouteOpt.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BBG.RouteOpt.Persistence.Services;

/// <summary>
/// Sipariş ve sipariş kalemleri (Order & OrderLine) için EF Core veri erişim ve iş kuralları servisi.
/// OR-01..OR-12 kurallarını eksiksiz uygular.
/// </summary>
public class OrderService : IOrderService
{
    private readonly RouteOptDbContext _dbContext;
    private readonly ILogger<OrderService> _logger;

    public OrderService(RouteOptDbContext dbContext, ILogger<OrderService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(OrderFilterDto? filter = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.Warehouse)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.PickingLocation)
                    .ThenInclude(pl => pl.WarehouseCell)
            .AsQueryable();

        if (filter != null)
        {
            if (filter.WarehouseId.HasValue && filter.WarehouseId.Value != Guid.Empty)
            {
                query = query.Where(o => o.WarehouseId == filter.WarehouseId.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(o => o.Status == filter.Status.Value);
            }

            if (filter.Priority.HasValue)
            {
                query = query.Where(o => o.Priority == filter.Priority.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim();
                query = query.Where(o => o.OrderNumber.Contains(term));
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= filter.EndDate.Value);
            }
        }

        var orders = await query
            .OrderByDescending(o => o.OrderDate)
            .ThenBy(o => o.OrderNumber)
            .ToListAsync(cancellationToken);

        return orders.Select(o =>
        {
            var lines = o.OrderLines.ToList();
            var distinctLocations = lines
                .Select(l => l.PickingLocation?.LocationCode)
                .Where(c => !string.IsNullOrEmpty(c))
                .Distinct()
                .ToList();

            return new OrderDto
            {
                Id = o.Id,
                WarehouseId = o.WarehouseId,
                WarehouseCode = o.Warehouse?.Code ?? string.Empty,
                WarehouseName = o.Warehouse?.Name ?? string.Empty,
                OrderNumber = o.OrderNumber,
                Status = o.Status,
                Priority = o.Priority,
                OrderDate = o.OrderDate,
                CreatedAt = o.CreatedAt,
                UpdatedAt = o.UpdatedAt,
                LineCount = lines.Count,
                DistinctProductCount = lines.Select(l => l.ProductId).Distinct().Count(),
                TotalQuantity = lines.Sum(l => l.Quantity),
                TotalWeight = lines.Sum(l => l.Quantity * (l.Product?.Weight ?? 0)),
                TotalVolume = lines.Sum(l => l.Quantity * (l.Product?.Volume ?? 0)),
                DistinctLocationsCount = distinctLocations.Count,
                LocationsSummary = distinctLocations.Count > 0 ? string.Join(", ", distinctLocations.Take(4)) : "-"
            };
        }).ToList();
    }

    public async Task<OrderDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.Warehouse)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.PickingLocation)
                    .ThenInclude(pl => pl.WarehouseCell)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order == null)
            return null;

        string? completedByName = null;
        if (order.CompletedByUserId.HasValue)
        {
            var user = await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == order.CompletedByUserId.Value, cancellationToken);
            completedByName = user?.FullName ?? user?.UserName;
        }

        var lines = order.OrderLines.OrderBy(l => l.InitialSequence).ToList();
        var distinctLocations = lines
            .Select(l => l.PickingLocation?.LocationCode)
            .Where(c => !string.IsNullOrEmpty(c))
            .Distinct()
            .ToList();

        return new OrderDetailDto
        {
            Id = order.Id,
            WarehouseId = order.WarehouseId,
            WarehouseCode = order.Warehouse?.Code ?? string.Empty,
            WarehouseName = order.Warehouse?.Name ?? string.Empty,
            OrderNumber = order.OrderNumber,
            Status = order.Status,
            Priority = order.Priority,
            OrderDate = order.OrderDate,
            Notes = order.Notes,
            PickingStartedAt = order.PickingStartedAt,
            PickingCompletedAt = order.PickingCompletedAt,
            CompletedByUserId = order.CompletedByUserId,
            CompletedByUserName = completedByName,
            RowVersion = order.RowVersion,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            LineCount = lines.Count,
            DistinctProductCount = lines.Select(l => l.ProductId).Distinct().Count(),
            TotalQuantity = lines.Sum(l => l.Quantity),
            TotalWeight = lines.Sum(l => l.Quantity * (l.Product?.Weight ?? 0)),
            TotalVolume = lines.Sum(l => l.Quantity * (l.Product?.Volume ?? 0)),
            DistinctLocationsCount = distinctLocations.Count,
            LocationsSummary = distinctLocations.Count > 0 ? string.Join(", ", distinctLocations) : "-",
            Lines = lines.Select(l => new OrderLineDto
            {
                Id = l.Id,
                OrderId = l.OrderId,
                ProductId = l.ProductId,
                ProductSku = l.Product?.Sku ?? string.Empty,
                ProductName = l.Product?.Name ?? string.Empty,
                ProductCategory = l.Product?.Category,
                PickingLocationId = l.PickingLocationId,
                LocationCode = l.PickingLocation?.LocationCode ?? string.Empty,
                CellRow = l.PickingLocation?.WarehouseCell?.Row ?? 0,
                CellColumn = l.PickingLocation?.WarehouseCell?.Column ?? 0,
                Quantity = l.Quantity,
                InitialSequence = l.InitialSequence,
                UnitWeight = l.Product?.Weight ?? 0,
                UnitVolume = l.Product?.Volume ?? 0,
                IsPicked = l.IsPicked,
                PickedAt = l.PickedAt,
                IsLocationVerified = l.PickingLocation != null && l.PickingLocation.IsActive
            }).ToList()
        };
    }

    public async Task<ServiceResult<Guid>> CreateAsync(CreateOrderDto dto, string? currentUserName = null, CancellationToken cancellationToken = default)
    {
        // Temel doğrulamalar
        if (dto.WarehouseId == Guid.Empty)
            return ServiceResult<Guid>.Failure("Geçerli bir depo seçilmelidir.");

        var orderNumber = dto.OrderNumber?.Trim();
        if (string.IsNullOrWhiteSpace(orderNumber))
            return ServiceResult<Guid>.Failure("Sipariş numarası boş bırakılamaz.");

        if (dto.Lines == null || dto.Lines.Count == 0)
            return ServiceResult<Guid>.Failure("Sipariş oluşturmak için en az 1 adet ürün kalemi eklenmelidir.");

        // Sipariş numarası benzersizliği
        var isUnique = !await _dbContext.Orders.AnyAsync(o => o.OrderNumber == orderNumber, cancellationToken);
        if (!isUnique)
            return ServiceResult<Guid>.Failure($"'{orderNumber}' numaralı sipariş sistemde zaten mevcuttur.");

        // OR-07: Tekrarlanan ürün kontrolü
        var duplicateProduct = dto.Lines.GroupBy(l => l.ProductId).FirstOrDefault(g => g.Count() > 1);
        if (duplicateProduct != null)
            return ServiceResult<Guid>.Failure("Aynı siparişte aynı ürün birden fazla satır olarak eklenemez (OR-07). Lütfen miktarı tek satırda belirtiniz.");

        // Depo ve hücreleri yükle (BFS kontrolü için)
        var warehouse = await _dbContext.Warehouses
            .Include(w => w.Cells)
            .FirstOrDefaultAsync(w => w.Id == dto.WarehouseId, cancellationToken);

        if (warehouse == null)
            return ServiceResult<Guid>.Failure("Seçilen depo sistemde bulunamadı.");

        // İlgili ürünleri ve toplama noktalarını yükle
        var productIds = dto.Lines.Select(l => l.ProductId).Distinct().ToList();
        var products = await _dbContext.Products
            .Include(p => p.PickingLocation)
                .ThenInclude(pl => pl.WarehouseCell)
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        if (products.Count != productIds.Count)
            return ServiceResult<Guid>.Failure("Seçilen ürünlerden biri veya birkaçı veritabanında bulunamadı.");

        // OR-05: Sıra numaralarını normalize et (1'den N'e kesintisiz)
        var sortedLines = dto.Lines
            .OrderBy(l => l.InitialSequence > 0 ? l.InitialSequence : int.MaxValue)
            .ToList();

        // Kalem bazlı iş kuralları (OR-01, OR-02, OR-03, OR-04, OR-06)
        var orderLines = new List<OrderLine>();
        for (int i = 0; i < sortedLines.Count; i++)
        {
            var lineDto = sortedLines[i];
            var product = products[lineDto.ProductId];

            // OR-01: Depo tutarlılığı
            if (product.WarehouseId != dto.WarehouseId)
            {
                return ServiceResult<Guid>.Failure($"'{product.Sku}' ürünü siparişin seçilen deposuna ait değildir (OR-01).");
            }

            if (product.PickingLocation == null || product.PickingLocation.WarehouseId != dto.WarehouseId)
            {
                return ServiceResult<Guid>.Failure($"'{product.Sku}' ürününün toplama noktası bu depoya ait değildir (OR-01).");
            }

            // OR-02: Aktif ürün
            if (!product.IsActive)
            {
                return ServiceResult<Guid>.Failure($"'{product.Sku}' ürünü pasif durumdadır. Yalnızca aktif ürünler siparişe eklenebilir (OR-02).");
            }

            // OR-03: Geçerli toplama noktası ve erişilebilirlik
            if (!product.PickingLocation.IsActive)
            {
                return ServiceResult<Guid>.Failure($"'{product.Sku}' ürününün toplama noktası ({product.PickingLocation.LocationCode}) pasiftir (OR-03).");
            }

            var cell = product.PickingLocation.WarehouseCell;
            if (cell == null || cell.CellType != WarehouseCellType.StorageRack)
            {
                return ServiceResult<Guid>.Failure($"'{product.Sku}' ürününün toplama noktası geçerli bir raf hücresine bağlı değildir (OR-03).");
            }

            // BFS Depot erişilebilirlik kontrolü
            var accessibility = WarehouseAccessibilityValidator.ValidateRackAccessibility(cell, warehouse.Cells, warehouse.RowCount, warehouse.ColumnCount);
            if (!accessibility.Succeeded)
            {
                return ServiceResult<Guid>.Failure($"'{product.Sku}' ürününün toplama noktasına ({product.PickingLocation.LocationCode}) Depot üzerinden yürüyüş yolu ile erişilemiyor (OR-03): {string.Join(", ", accessibility.Errors)}");
            }

            // OR-04: Miktar kontrolü
            if (lineDto.Quantity <= 0)
            {
                return ServiceResult<Guid>.Failure($"'{product.Sku}' ürünü için miktar 0'dan büyük olmalıdır (OR-04).");
            }

            // OR-05: Kesintisiz sıra (1..N) & OR-06: Lokasyon snapshot
            var orderLine = new OrderLine
            {
                ProductId = product.Id,
                PickingLocationId = product.PickingLocationId, // OR-06: Lokasyon snapshot
                Quantity = lineDto.Quantity,
                InitialSequence = i + 1, // OR-05: 1'den başlayan kesintisiz sıra
                IsPicked = false,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = currentUserName
            };

            orderLines.Add(orderLine);
        }

        // OR-11: Atomik transaction
        using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var order = new Order
            {
                WarehouseId = dto.WarehouseId,
                OrderNumber = orderNumber,
                Priority = dto.Priority < 1 ? 1 : (dto.Priority > 4 ? 4 : dto.Priority),
                OrderDate = dto.OrderDate != default ? dto.OrderDate : DateTime.UtcNow,
                Notes = dto.Notes?.Trim(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = currentUserName
            };

            // OrderLines ilişkisini ata
            foreach (var line in orderLines)
            {
                line.OrderId = order.Id;
                order.OrderLines.Add(line);
            }

            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Yeni sipariş oluşturuldu: {OrderNumber} (ID: {OrderId}), Kalem Sayısı: {LineCount}",
                order.OrderNumber, order.Id, order.OrderLines.Count);

            return ServiceResult<Guid>.Success(order.Id);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Sipariş oluşturulurken hata oluştu: {OrderNumber}", orderNumber);
            return ServiceResult<Guid>.Failure("Sipariş kaydedilirken veritabanı hatası oluştu.");
        }
    }

    public async Task<ServiceResult> UpdateAsync(UpdateOrderDto dto, string? currentUserName = null, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.Orders
            .Include(o => o.OrderLines)
            .FirstOrDefaultAsync(o => o.Id == dto.Id, cancellationToken);

        if (order == null)
            return ServiceResult.Failure("Güncellenecek sipariş bulunamadı.");

        // OR-08 & OR-09: Yaşam döngüsü kısıtları
        if (order.Status != OrderStatus.Ready)
        {
            return ServiceResult.Failure($"Yalnızca 'Hazır' (Ready) durumundaki siparişler düzenlenebilir. Bu siparişin durumu: {order.Status} (OR-08).");
        }

        if (dto.Lines == null || dto.Lines.Count == 0)
            return ServiceResult.Failure("Siparişte en az 1 adet ürün kalemi bulunmalıdır.");

        // OR-07: Tekrarlanan ürün kontrolü
        var duplicateProduct = dto.Lines.GroupBy(l => l.ProductId).FirstOrDefault(g => g.Count() > 1);
        if (duplicateProduct != null)
            return ServiceResult.Failure("Aynı siparişte aynı ürün birden fazla satır olarak eklenemez (OR-07). Lütfen miktarı tek satırda belirtiniz.");

        // Depo ve hücreleri yükle (BFS doğrulaması için)
        var warehouse = await _dbContext.Warehouses
            .Include(w => w.Cells)
            .FirstOrDefaultAsync(w => w.Id == order.WarehouseId, cancellationToken);

        if (warehouse == null)
            return ServiceResult.Failure("Siparişin bağlı olduğu depo bulunamadı.");

        // İlgili ürünleri yükle
        var productIds = dto.Lines.Select(l => l.ProductId).Distinct().ToList();
        var products = await _dbContext.Products
            .Include(p => p.PickingLocation)
                .ThenInclude(pl => pl.WarehouseCell)
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        if (products.Count != productIds.Count)
            return ServiceResult.Failure("Seçilen ürünlerden biri veya birkaçı veritabanında bulunamadı.");

        // OR-05: Sıra numaralarını normalize et
        var sortedLines = dto.Lines
            .OrderBy(l => l.InitialSequence > 0 ? l.InitialSequence : int.MaxValue)
            .ToList();

        var newOrderLines = new List<OrderLine>();
        for (int i = 0; i < sortedLines.Count; i++)
        {
            var lineDto = sortedLines[i];
            var product = products[lineDto.ProductId];

            // OR-01: Depo tutarlılığı
            if (product.WarehouseId != order.WarehouseId)
            {
                return ServiceResult.Failure($"'{product.Sku}' ürünü siparişin deposuna ait değildir (OR-01).");
            }

            if (product.PickingLocation == null || product.PickingLocation.WarehouseId != order.WarehouseId)
            {
                return ServiceResult.Failure($"'{product.Sku}' ürününün toplama noktası bu depoya ait değildir (OR-01).");
            }

            // OR-02: Aktif ürün
            if (!product.IsActive)
            {
                return ServiceResult.Failure($"'{product.Sku}' ürünü pasif durumdadır (OR-02).");
            }

            // OR-03: Aktif toplama noktası & BFS erişilebilirlik
            if (!product.PickingLocation.IsActive)
            {
                return ServiceResult.Failure($"'{product.Sku}' ürününün toplama noktası pasiftir (OR-03).");
            }

            var cell = product.PickingLocation.WarehouseCell;
            if (cell == null || cell.CellType != WarehouseCellType.StorageRack)
            {
                return ServiceResult.Failure($"'{product.Sku}' ürününün toplama noktası geçerli bir raf hücresine bağlı değildir (OR-03).");
            }

            var accessibility = WarehouseAccessibilityValidator.ValidateRackAccessibility(cell, warehouse.Cells, warehouse.RowCount, warehouse.ColumnCount);
            if (!accessibility.Succeeded)
            {
                return ServiceResult.Failure($"'{product.Sku}' ürününün toplama noktasına ({product.PickingLocation.LocationCode}) Depot üzerinden erişilemiyor (OR-03): {string.Join(", ", accessibility.Errors)}");
            }

            // OR-04: Pozitif miktar
            if (lineDto.Quantity <= 0)
            {
                return ServiceResult.Failure($"'{product.Sku}' için miktar 0'dan büyük olmalıdır (OR-04).");
            }

            newOrderLines.Add(new OrderLine
            {
                OrderId = order.Id,
                ProductId = product.Id,
                PickingLocationId = product.PickingLocationId, // OR-06: Snapshot
                Quantity = lineDto.Quantity,
                InitialSequence = i + 1, // OR-05: 1'den başlayan kesintisiz sıra
                IsPicked = false,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = currentUserName
            });
        }

        // OR-11: Atomik transaction & OR-12: Concurrency
        using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            // OR-12: RowVersion concurrency kontrolü
            if (dto.RowVersion != null && dto.RowVersion.Length > 0)
            {
                _dbContext.Entry(order).Property(o => o.RowVersion).OriginalValue = dto.RowVersion;
            }

            order.Priority = dto.Priority < 1 ? 1 : (dto.Priority > 4 ? 4 : dto.Priority);
            if (dto.OrderDate != default)
            {
                order.OrderDate = dto.OrderDate;
            }
            order.Notes = dto.Notes?.Trim();
            order.UpdatedAt = DateTime.UtcNow;
            order.UpdatedBy = currentUserName;

            // Eski kalemleri temizle, yeni kalemleri ekle
            _dbContext.OrderLines.RemoveRange(order.OrderLines);
            foreach (var newLine in newOrderLines)
            {
                order.OrderLines.Add(newLine);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Sipariş güncellendi: {OrderNumber} (ID: {OrderId})", order.OrderNumber, order.Id);
            return ServiceResult.Success();
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogWarning("Sipariş güncellemesinde eşzamanlılık çakışması (Concurrency Conflict): {OrderNumber}", order.OrderNumber);
            return ServiceResult.Failure("Sipariş başka bir kullanıcı veya işlem tarafından değiştirildi (Eşzamanlılık çakışması). Lütfen sayfayı yenileyip tekrar deneyiniz (OR-12).");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Sipariş güncellenirken hata oluştu: {OrderNumber}", order.OrderNumber);
            return ServiceResult.Failure("Sipariş güncellenirken bir hata oluştu.");
        }
    }

    public async Task<ServiceResult> CancelAsync(Guid id, string? reason = null, string? currentUserName = null, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        if (order == null)
            return ServiceResult.Failure("İptal edilecek sipariş bulunamadı.");

        // OR-09: Tamamlanan sipariş iptal edilemez
        if (order.Status == OrderStatus.Completed)
        {
            return ServiceResult.Failure("Tamamlanmış bir sipariş iptal edilemez (OR-09).");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            return ServiceResult.Failure("Sipariş zaten iptal edilmiş durumdadır.");
        }

        try
        {
            // OR-10: Domain metodu ile iptal
            order.Cancel(reason);
            order.UpdatedBy = currentUserName;

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Sipariş iptal edildi: {OrderNumber} (ID: {OrderId}), Neden: {Reason}",
                order.OrderNumber, order.Id, reason);

            return ServiceResult.Success();
        }
        catch (InvalidOperationException ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sipariş iptal edilirken hata oluştu: {OrderId}", id);
            return ServiceResult.Failure("Sipariş iptal edilirken bir hata oluştu.");
        }
    }

    public async Task<IReadOnlyList<OrderProductLookupDto>> GetAvailableProductsAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        var products = await _dbContext.Products
            .AsNoTracking()
            .Include(p => p.PickingLocation)
                .ThenInclude(pl => pl.WarehouseCell)
            .Where(p => p.WarehouseId == warehouseId && p.IsActive && p.PickingLocation.IsActive)
            .OrderBy(p => p.Sku)
            .Select(p => new OrderProductLookupDto
            {
                Id = p.Id,
                WarehouseId = p.WarehouseId,
                Sku = p.Sku,
                Name = p.Name,
                Category = p.Category,
                Weight = p.Weight,
                Volume = p.Volume,
                PickingLocationId = p.PickingLocationId,
                LocationCode = p.PickingLocation.LocationCode,
                CellRow = p.PickingLocation.WarehouseCell.Row,
                CellColumn = p.PickingLocation.WarehouseCell.Column,
                IsLocationActive = p.PickingLocation.IsActive
            })
            .ToListAsync(cancellationToken);

        return products;
    }

    public async Task<string> GenerateNextOrderNumberAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        var year = DateTime.UtcNow.Year;
        var prefix = $"SIP-{year}-";

        var count = await _dbContext.Orders
            .CountAsync(o => o.OrderNumber.StartsWith(prefix), cancellationToken);

        var nextNumber = count + 1;
        var candidate = $"{prefix}{nextNumber:D4}";

        // Çakışma varsa bir sonrakini bul
        while (await _dbContext.Orders.AnyAsync(o => o.OrderNumber == candidate, cancellationToken))
        {
            nextNumber++;
            candidate = $"{prefix}{nextNumber:D4}";
        }

        return candidate;
    }
}
