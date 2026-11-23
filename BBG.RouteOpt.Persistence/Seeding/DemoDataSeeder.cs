using System.Security.Claims;
using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Application.Common;
using BBG.RouteOpt.Domain.Entities;
using BBG.RouteOpt.Domain.Enums;
using BBG.RouteOpt.Persistence.Context;
using BBG.RouteOpt.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BBG.RouteOpt.Persistence.Seeding;

/// <summary>
/// Development ve Test ortamları için tam ilişkisel tutarlılıkta, deterministik ve idempotent demo veri tohumlama servisi.
/// </summary>
public class DemoDataSeeder : IDemoDataSeeder
{
    private readonly RouteOptDbContext _dbContext;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<DemoDataSeeder> _logger;

    public DemoDataSeeder(
        RouteOptDbContext dbContext,
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        IConfiguration configuration,
        IHostEnvironment environment,
        ILogger<DemoDataSeeder> logger)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _environment = environment;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // 1. Güvenlik Denetimi: Yalnızca Development veya Test ortamında çalışır
        if (!_environment.IsDevelopment() && !_environment.IsEnvironment("Test"))
        {
            _logger.LogWarning("DemoDataSeeder yalnızca Development ve Test ortamlarında çalıştırılabilir. Üretim ortamında seeding engellendi.");
            return;
        }

        var isEnabled = _configuration.GetValue<bool>("SeedSettings:EnableDemoData", true);
        if (!isEnabled)
        {
            _logger.LogInformation("DemoDataSeeder konfigürasyon üzerinden devre dışı bırakılmıştır.");
            return;
        }

        // 2. Veritabanı Bağlantı Kontrolü
        try
        {
            if (!await _dbContext.Database.CanConnectAsync(cancellationToken))
            {
                _logger.LogWarning("Veritabanına bağlanılamadı. Demo veri tohumlama işlemi atlandı.");
                return;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Veritabanı bağlantı denetimi başarısız oldu ({Message}). Demo veri tohumlama işlemi atlandı.", ex.Message);
            return;
        }

        _logger.LogInformation("RouteOpt DemoDataSeeder başlatılıyor...");

        try
        {
            // 3. Sıralı Idempotent Tohumlama
            await SeedRolesAsync(cancellationToken);
            await SeedUsersAsync(cancellationToken);
            await SeedWarehousesAndLayoutsAsync(cancellationToken);
            await SeedPickingLocationsAsync(cancellationToken);
            await SeedProductsAsync(cancellationToken);
            await SeedOrdersAsync(cancellationToken);

            _logger.LogInformation("RouteOpt DemoDataSeeder başarıyla tamamlandı.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Demo veriler tohumlanırken beklenmeyen bir hata oluştu.");
        }
    }

    private async Task SeedRolesAsync(CancellationToken cancellationToken)
    {
        var rolesToEnsure = new[]
        {
            (SystemRoles.Admin, "Sistem Yöneticisi", "Tüm sistem yetkilerine sahiptir."),
            (SystemRoles.WarehouseManager, "Depo Yöneticisi", "Depo, ürün, toplama noktası ve siparişleri yönetir."),
            (SystemRoles.Researcher, "Araştırmacı", "Rota optimizasyonu ve deneyleri yürütür."),
            (SystemRoles.Picker, "Toplama Personeli", "Sipariş toplama işlemlerini gerçekleştirir."),
            (SystemRoles.Viewer, "Görüntüleyici", "Yalnızca görüntüleme (salt okunur) yetkisine sahiptir.")
        };

        foreach (var (roleName, displayName, description) in rolesToEnsure)
        {
            var existingRole = await _roleManager.FindByNameAsync(roleName);
            if (existingRole == null)
            {
                var role = new AppRole
                {
                    Id = Guid.NewGuid(),
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant(),
                    DisplayName = displayName,
                    Description = description,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await _roleManager.CreateAsync(role);
                if (createResult.Succeeded)
                {
                    _logger.LogInformation("Demo rol oluşturuldu: {RoleName}", roleName);

                    // Rol izinlerini ata
                    var defaultPermissions = PermissionCatalog.GetDefaultPermissionsForRole(roleName);
                    foreach (var perm in defaultPermissions)
                    {
                        await _roleManager.AddClaimAsync(role, new Claim(CustomClaimTypes.Permission, perm));
                    }
                }
            }
            else if (roleName == SystemRoles.Viewer)
            {
                // Viewer rolü varsa ve izinleri eksikse tamamla
                var existingClaims = await _roleManager.GetClaimsAsync(existingRole);
                if (!existingClaims.Any())
                {
                    var viewerPermissions = PermissionCatalog.GetViewerPermissions();
                    foreach (var perm in viewerPermissions)
                    {
                        await _roleManager.AddClaimAsync(existingRole, new Claim(CustomClaimTypes.Permission, perm));
                    }
                }
            }
        }
    }

    private async Task SeedUsersAsync(CancellationToken cancellationToken)
    {
        var defaultPassword = _configuration["SeedSettings:DefaultPassword"] ?? "RouteOpt_Dev2026!";

        var demoUsers = new[]
        {
            ("berk.gelenbe", "Berk Gelenbe", "berk.gelenbe@routeopt.local", SystemRoles.Admin, true),
            ("efe.uzunkaya", "Efe Uzunkaya", "efe.uzunkaya@routeopt.local", SystemRoles.Researcher, true),
            ("sude.yilmaz", "Sude Yılmaz", "sude.yilmaz@routeopt.local", SystemRoles.Researcher, true),
            ("deniz.hancer", "Deniz Hançer", "deniz.hancer@routeopt.local", SystemRoles.Picker, true),
            ("mert.demir", "Mert Demir", "mert.demir@routeopt.local", SystemRoles.WarehouseManager, true),
            ("ayse.kaya", "Ayşe Kaya", "ayse.kaya@routeopt.local", SystemRoles.Viewer, true),
            ("selin.arslan", "Selin Arslan", "selin.arslan@routeopt.local", SystemRoles.Picker, false) // Pasif kullanıcı
        };

        foreach (var (userName, fullName, email, roleName, isActive) in demoUsers)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                var newUser = new AppUser
                {
                    Id = Guid.NewGuid(),
                    UserName = userName,
                    Email = email,
                    FullName = fullName,
                    IsActive = isActive,
                    EmailConfirmed = true,
                    LockoutEnabled = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(newUser, defaultPassword);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(newUser, roleName);
                    _logger.LogInformation("Demo kullanıcı oluşturuldu: {UserName} ({RoleName}, Aktif: {IsActive})",
                        userName, roleName, isActive);
                }
                else
                {
                    _logger.LogWarning("Demo kullanıcı oluşturulamadı: {UserName}, Hata: {Errors}",
                        userName, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    private async Task SeedWarehousesAndLayoutsAsync(CancellationToken cancellationToken)
    {
        var warehouseDefs = new[]
        {
            new { Code = "WH-001", Name = "Merkez Depo", Rows = 12, Cols = 16, Width = 24.0, Length = 32.0, Desc = "Ana lojistik ve dağıtım merkezi (12x16)" },
            new { Code = "WH-002", Name = "Bölge Deposu", Rows = 10, Cols = 12, Width = 20.0, Length = 24.0, Desc = "Bölgesel transfer ve sipariş hazırlama deposu (10x12)" },
            new { Code = "WH-003", Name = "Büyük Dağıtım Deposu", Rows = 20, Cols = 24, Width = 40.0, Length = 48.0, Desc = "Yüksek kapasiteli ulusal dağıtım merkezi (20x24)" }
        };

        foreach (var def in warehouseDefs)
        {
            var existingWh = await _dbContext.Warehouses
                .Include(w => w.Cells)
                .FirstOrDefaultAsync(w => w.Code == def.Code, cancellationToken);

            if (existingWh == null)
            {
                var warehouse = new Warehouse
                {
                    Code = def.Code,
                    Name = def.Name,
                    Description = def.Desc,
                    RowCount = def.Rows,
                    ColumnCount = def.Cols,
                    Width = def.Width,
                    Length = def.Length,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "SystemSeed"
                };

                // Hücreleri deterministik oluştur
                GenerateDeterministicCells(warehouse);

                _dbContext.Warehouses.Add(warehouse);
                await _dbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Demo depo ve yerleşimi oluşturuldu: {Code} ({Rows}x{Cols}, Toplam Hücre: {CellCount})",
                    def.Code, def.Rows, def.Cols, warehouse.Cells.Count);
            }
            else if (existingWh.Cells.Count == 0)
            {
                GenerateDeterministicCells(existingWh);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }

    private static void GenerateDeterministicCells(Warehouse warehouse)
    {
        var rows = warehouse.RowCount;
        var cols = warehouse.ColumnCount;
        var cellWidth = cols > 0 ? warehouse.Width / cols : 1.0;
        var cellLength = rows > 0 ? warehouse.Length / rows : 1.0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                var cellType = WarehouseCellType.StorageRack;
                int? aisleNumber = null;

                // 1. (0, 0) -> Tam olarak 1 adet Depot (BR-011)
                if (r == 0 && c == 0)
                {
                    cellType = WarehouseCellType.Depot;
                }
                // 2. Paketleme İstasyonu (Sağ üst köşe)
                else if (r == 0 && c == cols - 1)
                {
                    cellType = WarehouseCellType.PackingStation;
                }
                // 3. Çevre ve Ana Yürüyüş Koridorları
                else if (r == 0 || r == rows - 1 || c == 0 || c == cols - 1 || r % 3 == 0 || c % 4 == 0)
                {
                    cellType = WarehouseCellType.Walkway;
                    if (r % 3 == 0)
                    {
                        aisleNumber = r / 3;
                    }
                }
                // 4. Deterministik Kolon / Engel Hücreleri (Merkez kesişimlerde)
                else if (r % 3 == 1 && c % 6 == 3)
                {
                    cellType = WarehouseCellType.Obstacle;
                }
                // 5. Geriye kalanlar StorageRack (Raf)
                else
                {
                    cellType = WarehouseCellType.StorageRack;
                    aisleNumber = (r / 3) + 1;
                }

                var isAccessible = cellType == WarehouseCellType.Walkway || cellType == WarehouseCellType.Depot;

                warehouse.Cells.Add(new WarehouseCell
                {
                    WarehouseId = warehouse.Id,
                    Row = r,
                    Column = c,
                    CellType = cellType,
                    XCoordinate = (c + 0.5) * cellWidth,
                    YCoordinate = (r + 0.5) * cellLength,
                    IsAccessible = isAccessible,
                    AisleNumber = aisleNumber,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "SystemSeed"
                });
            }
        }
    }

    private async Task SeedPickingLocationsAsync(CancellationToken cancellationToken)
    {
        var warehouses = await _dbContext.Warehouses
            .Include(w => w.Cells)
            .Include(w => w.PickingLocations)
            .ToListAsync(cancellationToken);

        foreach (var wh in warehouses)
        {
            if (wh.PickingLocations.Count > 0)
                continue; // Zaten mevcutsa atla

            // Uygun StorageRack hücrelerini bul
            var rackCells = wh.Cells
                .Where(c => c.CellType == WarehouseCellType.StorageRack)
                .OrderBy(c => c.Row)
                .ThenBy(c => c.Column)
                .ToList();

            var locationIndex = 1;
            var targetCount = wh.Code switch
            {
                "WH-001" => 18,
                "WH-002" => 12,
                "WH-003" => 15,
                _ => 10
            };

            var selectedCells = rackCells.Take(targetCount).ToList();

            foreach (var cell in selectedCells)
            {
                var aisleCode = $"A{(cell.AisleNumber ?? 1):D2}";
                var rackCode = $"R{locationIndex:D2}";
                var locCode = $"{wh.Code}-{aisleCode}-{rackCode}-S01";

                wh.PickingLocations.Add(new PickingLocation
                {
                    WarehouseId = wh.Id,
                    WarehouseCellId = cell.Id,
                    LocationCode = locCode,
                    Aisle = aisleCode,
                    Rack = rackCode,
                    Shelf = "S01",
                    Position = "P01",
                    Side = (locationIndex % 2 == 0) ? LocationSide.Right : LocationSide.Left,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "SystemSeed"
                });

                // Bazı hücrelere ikinci kat/göz toplama noktası ekle (PR-05 ve 1 Cell -> N Locations testi)
                if (locationIndex % 3 == 0)
                {
                    var secondLocCode = $"{wh.Code}-{aisleCode}-{rackCode}-S02";
                    wh.PickingLocations.Add(new PickingLocation
                    {
                        WarehouseId = wh.Id,
                        WarehouseCellId = cell.Id,
                        LocationCode = secondLocCode,
                        Aisle = aisleCode,
                        Rack = rackCode,
                        Shelf = "S02",
                        Position = "P02",
                        Side = (locationIndex % 2 == 0) ? LocationSide.Right : LocationSide.Left,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "SystemSeed"
                    });
                }

                locationIndex++;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("{Code} için {Count} adet toplama noktası tohumlandı.", wh.Code, wh.PickingLocations.Count);
        }
    }

    private async Task SeedProductsAsync(CancellationToken cancellationToken)
    {
        var warehouses = await _dbContext.Warehouses
            .Include(w => w.PickingLocations)
            .Include(w => w.Products)
            .ToListAsync(cancellationToken);

        var sampleCatalog = new[]
        {
            ("Hidrolik Sıvısı 4L", "Kimyasal", 3.80, 0.0040, 15.0, 30.0, 15.0),
            ("Hidrolik Conta Takımı M8", "Hırdavat", 0.35, 0.0005, 10.0, 5.0, 10.0),
            ("LED Far Ampul Seti H7", "Otomotiv", 0.45, 0.0012, 12.0, 8.0, 12.0),
            ("Hava Filtresi HEPA Pro", "Filtre", 0.85, 0.0050, 25.0, 10.0, 20.0),
            ("Fren Balatası Ön Takım", "Otomotiv", 2.20, 0.0025, 18.0, 8.0, 15.0),
            ("Motor Yağı 5W-30 Tam Sentetik", "Madeni Yağ", 4.50, 0.0050, 20.0, 32.0, 12.0),
            ("Buji İridyum 4'lü Paket", "Ateşleme", 0.25, 0.0006, 10.0, 4.0, 10.0),
            ("Akü 12V 72Ah Kapalı Bakımsız", "Elektrik", 16.50, 0.0150, 28.0, 19.0, 18.0),
            ("Antifriz Kırmızı Organik 3L", "Kimyasal", 3.20, 0.0035, 14.0, 28.0, 14.0),
            ("Silecek Takımı Hibrit 600mm", "Aksesuar", 0.50, 0.0020, 65.0, 6.0, 6.0),
            ("Tork Anahtarı 1/2 inç Profesyonel", "El Aletleri", 1.80, 0.0030, 45.0, 8.0, 8.0),
            ("Dijital Kumpas 150mm Paslanmaz", "Ölçüm Aleti", 0.30, 0.0008, 25.0, 3.0, 9.0),
            ("Endüstriyel Temizleme Spreyi 500ml", "Kimyasal", 0.55, 0.0008, 7.0, 24.0, 7.0),
            ("Somun Sıkma Lokma Takımı 24 Parça", "El Aletleri", 3.40, 0.0060, 35.0, 8.0, 25.0),
            ("İş Güvenliği Eldiveni Nitril L", "İş Güvenliği", 0.12, 0.0004, 15.0, 2.0, 10.0),
            ("Şarjlı Matkap Vidalama 18V", "Elektrikli Alet", 2.60, 0.0080, 30.0, 25.0, 10.0),
            ("Lityum Gres Yağı 400g Kartuş", "Madeni Yağ", 0.45, 0.0006, 6.0, 23.0, 6.0),
            ("Karbüratör Temizleyici Sprey", "Kimyasal", 0.48, 0.0007, 7.0, 22.0, 7.0),
            ("Triger Kayış Seti Takviyeli", "Motor Parçası", 1.10, 0.0022, 22.0, 7.0, 20.0),
            ("Termostat Gövdesi Alüminyum", "Soğutma", 0.75, 0.0018, 14.0, 12.0, 11.0),
            ("Radyatör Hortumu Üst EPDM", "Soğutma", 0.40, 0.0025, 35.0, 6.0, 6.0),
            ("Debriyaj Baskı Balata Seti", "Şanzıman", 5.80, 0.0090, 28.0, 9.0, 28.0),
            ("Amortisör Ön Gazlı Standart", "Süspansiyon", 4.20, 0.0085, 55.0, 12.0, 12.0),
            ("Salıncak Burcu Poliüretan", "Süspansiyon", 0.60, 0.0010, 10.0, 8.0, 10.0),
            ("Tekerlek Rulman Kiti Çift Sıralı", "Rulman", 0.95, 0.0012, 12.0, 6.0, 12.0)
        };

        foreach (var wh in warehouses)
        {
            if (wh.Products.Count > 0)
                continue;

            var locations = wh.PickingLocations.ToList();
            if (locations.Count == 0)
                continue;

            var targetProductCount = wh.Code switch
            {
                "WH-001" => 30,
                "WH-002" => 18,
                "WH-003" => 24,
                _ => 15
            };

            for (int i = 0; i < targetProductCount; i++)
            {
                var sample = sampleCatalog[i % sampleCatalog.Length];
                var assignedLocation = locations[i % locations.Count];

                var sku = $"{wh.Code}-SKU-{(1000 + i + 1)}";
                var barcode = $"86900{wh.Code.Replace("-", "")}{(10000 + i + 1)}";
                var isItemActive = (i != 4); // 5. ürünü pasif yap (test senaryoları için)

                wh.Products.Add(new Product
                {
                    WarehouseId = wh.Id,
                    PickingLocationId = assignedLocation.Id,
                    Sku = sku,
                    Name = $"{sample.Item1} ({wh.Code})",
                    Barcode = barcode,
                    Category = sample.Item2,
                    Description = $"{sample.Item2} kategorisinde yüksek standartlı ürün. Depo: {wh.Code}",
                    Weight = sample.Item3,
                    Volume = sample.Item4,
                    Width = sample.Item5,
                    Height = sample.Item6,
                    Depth = sample.Item7,
                    IsActive = isItemActive,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "SystemSeed"
                });
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("{Code} için {Count} adet ürün tohumlandı.", wh.Code, wh.Products.Count);
        }
    }

    private async Task SeedOrdersAsync(CancellationToken cancellationToken)
    {
        var existingOrdersCount = await _dbContext.Orders.CountAsync(cancellationToken);
        if (existingOrdersCount >= 25)
        {
            _logger.LogInformation("Sistemde zaten {Count} sipariş mevcut. Demo sipariş tohumlama atlandı.", existingOrdersCount);
            return;
        }

        var warehouses = await _dbContext.Warehouses
            .Include(w => w.Products)
                .ThenInclude(p => p.PickingLocation)
            .ToListAsync(cancellationToken);

        var pickerUser = await _userManager.FindByNameAsync("deniz.hancer");
        var completedById = pickerUser?.Id ?? Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

        // İstenen Sipariş Dağılımı:
        // 15 Ready, 5 InProgress, 3 Completed, 2 Cancelled = Toplam 25 Sipariş
        var statusDistribution = new List<OrderStatus>();
        for (int i = 0; i < 15; i++) statusDistribution.Add(OrderStatus.Ready);
        for (int i = 0; i < 5; i++) statusDistribution.Add(OrderStatus.InProgress);
        for (int i = 0; i < 3; i++) statusDistribution.Add(OrderStatus.Completed);
        for (int i = 0; i < 2; i++) statusDistribution.Add(OrderStatus.Cancelled);

        var year = DateTime.UtcNow.Year;
        var ordersToInsert = new List<Order>();

        for (int i = 0; i < statusDistribution.Count; i++)
        {
            var orderNum = $"SIP-{year}-{(i + 1):D4}";
            if (await _dbContext.Orders.AnyAsync(o => o.OrderNumber == orderNum, cancellationToken))
                continue;

            var targetStatus = statusDistribution[i];
            var wh = warehouses[i % warehouses.Count];
            var activeProducts = wh.Products.Where(p => p.IsActive && p.PickingLocation.IsActive).ToList();

            if (activeProducts.Count < 2)
                continue;

            var priority = (i % 4) + 1; // 1..4
            var orderDate = DateTime.UtcNow.AddDays(-(25 - i)).AddHours(i % 8);

            var order = new Order
            {
                WarehouseId = wh.Id,
                OrderNumber = orderNum,
                Priority = priority,
                OrderDate = orderDate,
                Notes = $"Demo sipariş test kaydı. Depo: {wh.Code}, Hedef Durum: {targetStatus}",
                CreatedAt = orderDate,
                CreatedBy = "SystemSeed"
            };

            // 2 ila 6 adet tekil ürün kalemi ekle
            var lineCount = 2 + (i % 5);
            var selectedProducts = activeProducts.Take(lineCount).ToList();

            int seq = 1;
            foreach (var prod in selectedProducts)
            {
                var qty = 1 + ((i + seq) % 6);
                var orderLine = new OrderLine
                {
                    OrderId = order.Id,
                    ProductId = prod.Id,
                    PickingLocationId = prod.PickingLocationId, // OR-06: Lokasyon snapshot
                    Quantity = qty,
                    InitialSequence = seq++, // OR-05: 1'den başlayan sıra
                    IsPicked = targetStatus == OrderStatus.Completed,
                    PickedAt = targetStatus == OrderStatus.Completed ? orderDate.AddMinutes(30) : null,
                    CreatedAt = orderDate,
                    CreatedBy = "SystemSeed"
                };

                order.OrderLines.Add(orderLine);
            }

            // Durum geçişlerini Domain metotlarıyla uygula
            switch (targetStatus)
            {
                case OrderStatus.Ready:
                    // Varsayılan
                    break;
                case OrderStatus.InProgress:
                    order.StartPicking();
                    break;
                case OrderStatus.Completed:
                    order.StartPicking();
                    order.CompletePicking(completedById);
                    break;
                case OrderStatus.Cancelled:
                    order.Cancel("Müşteri talebiyle iptal edildi — Demo test senaryosu");
                    break;
            }

            ordersToInsert.Add(order);
        }

        if (ordersToInsert.Count > 0)
        {
            _dbContext.Orders.AddRange(ordersToInsert);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("{Count} adet demo sipariş başarıyla tohumlandı (15 Ready, 5 InProgress, 3 Completed, 2 Cancelled).",
                ordersToInsert.Count);
        }
    }
}
