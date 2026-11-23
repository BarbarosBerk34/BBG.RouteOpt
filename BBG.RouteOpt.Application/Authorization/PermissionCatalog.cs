namespace BBG.RouteOpt.Application.Authorization;

/// <summary>
/// RouteOpt izin (permission) kataloğu.
/// Tüm yetkilerin Türkçe grup, görünen ad ve açıklamalarını merkezi olarak sunar.
/// </summary>
public static class PermissionCatalog
{
    private static readonly IReadOnlyList<PermissionDefinition> _allPermissions = new List<PermissionDefinition>
    {
        // Dashboard
        new(
            Permissions.Dashboard.View,
            "Dashboard",
            "Dashboard Görüntüleme",
            "Sistem özet göstergelerini ve istatistikleri görüntüleme yetkisi."),

        // Depo Yönetimi
        new(
            Permissions.Warehouses.View,
            "Depo Yönetimi",
            "Depoları Görüntüleme",
            "Depo ve fiziki alan tanımlarını listeleme ve detaylarını inceleme yetkisi."),
        new(
            Permissions.Warehouses.Create,
            "Depo Yönetimi",
            "Yeni Depo Oluşturma",
            "Sisteme yeni depo ve depo şablonu ekleme yetkisi."),
        new(
            Permissions.Warehouses.Edit,
            "Depo Yönetimi",
            "Depo Düzenleme",
            "Mevcut depo bilgilerini ve yapılandırmalarını güncelleme yetkisi."),
        new(
            Permissions.Warehouses.Delete,
            "Depo Yönetimi",
            "Depo Silme",
            "Sistemdeki depoları arşivleme veya silme yetkisi."),
        new(
            Permissions.WarehouseLayouts.View,
            "Depo Yönetimi",
            "Depo Yerleşimlerini Görüntüleme",
            "Depo grid, koridor ve hücre haritalarını inceleme yetkisi."),
        new(
            Permissions.WarehouseLayouts.Manage,
            "Depo Yönetimi",
            "Depo Yerleşimlerini Yönetme",
            "Depo koridor, hücre tipi ve topoloji yerleşimlerini düzenleme yetkisi."),

        // Ürün Yönetimi
        new(
            Permissions.Products.View,
            "Ürün Yönetimi",
            "Ürünleri Görüntüleme",
            "Ürün kataloğunu ve stok kalemlerini listeleme yetkisi."),
        new(
            Permissions.Products.Create,
            "Ürün Yönetimi",
            "Yeni Ürün Tanımlama",
            "Kataloğa yeni ürün ve SKU ekleme yetkisi."),
        new(
            Permissions.Products.Edit,
            "Ürün Yönetimi",
            "Ürün Düzenleme",
            "Ürün bilgilerini, boyutlarını ve özelliklerini güncelleme yetkisi."),
        new(
            Permissions.Products.Delete,
            "Ürün Yönetimi",
            "Ürün Silme",
            "Ürün kayıtlarını arşivleme veya sistemden kaldırma yetkisi."),
        new(
            Permissions.PickingLocations.View,
            "Ürün Yönetimi",
            "Toplama Noktalarını Görüntüleme",
            "Ürünlerin atandığı raf ve toplama adreslerini listeleme yetkisi."),
        new(
            Permissions.PickingLocations.Manage,
            "Ürün Yönetimi",
            "Toplama Noktalarını Yönetme",
            "Hücrelere ürün atama ve toplama lokasyonlarını güncelleme yetkisi."),

        // Sipariş Yönetimi
        new(
            Permissions.Orders.View,
            "Sipariş Yönetimi",
            "Siparişleri Görüntüleme",
            "Toplama siparişlerini ve sipariş kalemlerini inceleme yetkisi."),
        new(
            Permissions.Orders.Create,
            "Sipariş Yönetimi",
            "Yeni Sipariş Oluşturma",
            "Sisteme manuel veya toplu sipariş girişi yapma yetkisi."),
        new(
            Permissions.Orders.Edit,
            "Sipariş Yönetimi",
            "Sipariş Düzenleme",
            "Bekleyen sipariş bilgilerini ve önceliklerini güncelleme yetkisi."),
        new(
            Permissions.Orders.Cancel,
            "Sipariş Yönetimi",
            "Sipariş İptal Etme",
            "Henüz toplanmamış siparişleri iptal etme yetkisi."),

        // Rota Optimizasyonu
        new(
            Permissions.Optimizations.View,
            "Rota Optimizasyonu",
            "Optimizasyonları Görüntüleme",
            "Rota optimizasyon çalışmalarını ve sonuç analizlerini inceleme yetkisi."),
        new(
            Permissions.Optimizations.Execute,
            "Rota Optimizasyonu",
            "Optimizasyon Çalıştırma",
            "Sipariş toplama algoritmalarını (TSP, Heuristic, vb.) koşturma yetkisi."),

        // Deney Yönetimi
        new(
            Permissions.Experiments.View,
            "Deney Yönetimi",
            "Deneyleri Görüntüleme",
            "Akademik deney senaryolarını ve kıyaslama raporlarını görüntüleme yetkisi."),
        new(
            Permissions.Experiments.Manage,
            "Deney Yönetimi",
            "Deney Senaryolarını Yönetme",
            "Yeni deney parametreleri ve senaryo setleri oluşturma yetkisi."),
        new(
            Permissions.Experiments.Execute,
            "Deney Yönetimi",
            "Deney Çalıştırma",
            "Toplu kıyaslama ve benzetim deneylerini başlatma yetkisi."),

        // Toplama İşlemleri
        new(
            Permissions.Picking.View,
            "Toplama İşlemleri",
            "Toplama Rotalarını Görüntüleme",
            "Operatör bazlı veya aktif toplama rotalarını görüntüleme yetkisi."),
        new(
            Permissions.Picking.Start,
            "Toplama İşlemleri",
            "Toplamayı Başlatma",
            "Sipariş toplama sürecini sahada aktif hale getirme yetkisi."),
        new(
            Permissions.Picking.Complete,
            "Toplama İşlemleri",
            "Toplamayı Tamamlama",
            "Sipariş toplama işlemini onaylayıp tamamlama yetkisi."),

        // Kullanıcı Yönetimi
        new(
            Permissions.Users.View,
            "Kullanıcı Yönetimi",
            "Kullanıcıları Görüntüleme",
            "Sistem kullanıcılarını ve rollerini listeleme yetkisi."),
        new(
            Permissions.Users.Create,
            "Kullanıcı Yönetimi",
            "Kullanıcı Oluşturma",
            "Sisteme yeni kullanıcı ekleme ve ilk rol atamasını yapma yetkisi."),
        new(
            Permissions.Users.Edit,
            "Kullanıcı Yönetimi",
            "Kullanıcı Düzenleme",
            "Kullanıcı bilgilerini, rollerini ve parolasını güncelleme yetkisi."),
        new(
            Permissions.Users.Deactivate,
            "Kullanıcı Yönetimi",
            "Kullanıcı Durumunu Yönetme (Aktif/Pasif)",
            "Kullanıcı hesaplarını askıya alma veya yeniden aktifleştirme yetkisi."),

        // Rol Yönetimi
        new(
            Permissions.Roles.View,
            "Rol Yönetimi",
            "Rolleri Görüntüleme",
            "Sistemdeki rolleri ve atanmış kullanıcı sayılarını listeleme yetkisi."),
        new(
            Permissions.Roles.Manage,
            "Rol Yönetimi",
            "Rol Tanımlarını Yönetme",
            "Yeni özel rol oluşturma, rol adı ve açıklamalarını düzenleme yetkisi."),
        new(
            Permissions.Roles.PermissionsManage,
            "Rol Yönetimi",
            "Rol İzinlerini Yönetme",
            "Rollere ait yetki/izin (RoleClaim) matrisini güncelleme yetkisi.")
    };

    private static readonly Dictionary<string, PermissionDefinition> _permissionsByKey =
        _allPermissions.ToDictionary(p => p.Key, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Sistemdeki tüm yetki tanımlarını getirir.
    /// </summary>
    public static IReadOnlyList<PermissionDefinition> GetAll() => _allPermissions;

    /// <summary>
    /// Yetkileri grup adına göre gruplandırılmış olarak getirir.
    /// </summary>
    public static IReadOnlyDictionary<string, List<PermissionDefinition>> GetGrouped()
    {
        return _allPermissions
            .GroupBy(p => p.Group)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    /// <summary>
    /// Belirtilen anahtarın katalogda geçerli bir yetki olup olmadığını kontrol eder.
    /// </summary>
    public static bool IsValid(string? permissionKey)
    {
        if (string.IsNullOrWhiteSpace(permissionKey))
            return false;

        return _permissionsByKey.ContainsKey(permissionKey.Trim());
    }

    /// <summary>
    /// Belirtilen anahtara karşılık gelen yetki tanımını bulur.
    /// </summary>
    public static PermissionDefinition? Find(string? permissionKey)
    {
        if (string.IsNullOrWhiteSpace(permissionKey))
            return null;

        _permissionsByKey.TryGetValue(permissionKey.Trim(), out var definition);
        return definition;
    }

    /// <summary>
    /// Admin rolü için varsayılan yetki listesini döner (Tüm Yetkiler).
    /// </summary>
    public static IReadOnlyList<string> GetAdminPermissions() => Permissions.All;

    /// <summary>
    /// WarehouseManager (Depo Yöneticisi) rolü için varsayılan yetkiler.
    /// </summary>
    public static IReadOnlyList<string> GetWarehouseManagerPermissions() => new[]
    {
        Permissions.Dashboard.View,

        Permissions.Warehouses.View,
        Permissions.Warehouses.Create,
        Permissions.Warehouses.Edit,
        Permissions.Warehouses.Delete,

        Permissions.WarehouseLayouts.View,
        Permissions.WarehouseLayouts.Manage,

        Permissions.Products.View,
        Permissions.Products.Create,
        Permissions.Products.Edit,
        Permissions.Products.Delete,

        Permissions.PickingLocations.View,
        Permissions.PickingLocations.Manage,

        Permissions.Orders.View,
        Permissions.Orders.Create,
        Permissions.Orders.Edit,
        Permissions.Orders.Cancel,

        Permissions.Optimizations.View,
        Permissions.Optimizations.Execute
    };

    /// <summary>
    /// Researcher (Araştırmacı) rolü için varsayılan yetkiler.
    /// </summary>
    public static IReadOnlyList<string> GetResearcherPermissions() => new[]
    {
        Permissions.Dashboard.View,

        Permissions.Warehouses.View,
        Permissions.WarehouseLayouts.View,

        Permissions.Products.View,
        Permissions.PickingLocations.View,

        Permissions.Orders.View,

        Permissions.Optimizations.View,
        Permissions.Optimizations.Execute,

        Permissions.Experiments.View,
        Permissions.Experiments.Manage,
        Permissions.Experiments.Execute
    };

    /// <summary>
    /// Picker (Toplama Personeli) rolü için varsayılan yetkiler.
    /// </summary>
    public static IReadOnlyList<string> GetPickerPermissions() => new[]
    {
        Permissions.Dashboard.View,

        Permissions.Picking.View,
        Permissions.Picking.Start,
        Permissions.Picking.Complete
    };

    /// <summary>
    /// Viewer (Görüntüleyici) rolü için varsayılan yetkiler (Salt Okunur).
    /// Yazma, silme, yönetme veya optimizasyon çalıştırma yetkisi içermez.
    /// </summary>
    public static IReadOnlyList<string> GetViewerPermissions() => new[]
    {
        Permissions.Dashboard.View,

        Permissions.Warehouses.View,
        Permissions.WarehouseLayouts.View,

        Permissions.Products.View,
        Permissions.PickingLocations.View,

        Permissions.Orders.View,

        Permissions.Optimizations.View,
        Permissions.Experiments.View,
        Permissions.Picking.View
    };

    /// <summary>
    /// Rol adına göre varsayılan yetki listesini döner.
    /// </summary>
    public static IReadOnlyList<string> GetDefaultPermissionsForRole(string? roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
            return Array.Empty<string>();

        if (roleName.Equals(SystemRoles.Admin, StringComparison.OrdinalIgnoreCase))
            return GetAdminPermissions();

        if (roleName.Equals(SystemRoles.WarehouseManager, StringComparison.OrdinalIgnoreCase))
            return GetWarehouseManagerPermissions();

        if (roleName.Equals(SystemRoles.Researcher, StringComparison.OrdinalIgnoreCase))
            return GetResearcherPermissions();

        if (roleName.Equals(SystemRoles.Picker, StringComparison.OrdinalIgnoreCase))
            return GetPickerPermissions();

        if (roleName.Equals(SystemRoles.Viewer, StringComparison.OrdinalIgnoreCase))
            return GetViewerPermissions();

        return Array.Empty<string>();
    }
}
