using BBG.RouteOpt.Application.Authorization;

namespace BBG.RouteOpt.Persistence.Identity;

/// <summary>
/// Geriye dönük uyumluluk ve Persistence katmanında rol erişimi için AppRoles sınıfı.
/// SystemRoles sabitlerini referans alır.
/// </summary>
public static class AppRoles
{
    public const string Admin = SystemRoles.Admin;
    public const string WarehouseManager = SystemRoles.WarehouseManager;
    public const string Researcher = SystemRoles.Researcher;
    public const string Picker = SystemRoles.Picker;
    public const string Viewer = SystemRoles.Viewer;

    public static readonly IReadOnlyList<string> All = SystemRoles.All;
}
