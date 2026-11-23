namespace BBG.RouteOpt.Application.Authorization;

/// <summary>
/// RouteOpt sistem rollerini merkezi olarak barındıran sabitler sınıfı.
/// Sistem rollerinin teknik adları değiştirilemez ve silinemez.
/// </summary>
public static class SystemRoles
{
    public const string Admin = "Admin";
    public const string WarehouseManager = "WarehouseManager";
    public const string Researcher = "Researcher";
    public const string Picker = "Picker";
    public const string Viewer = "Viewer";

    /// <summary>
    /// Sistemde tanımlı tüm temel sistem rollerinin listesi.
    /// </summary>
    public static readonly IReadOnlyList<string> All = new[]
    {
        Admin,
        WarehouseManager,
        Researcher,
        Picker,
        Viewer
    };

    /// <summary>
    /// Belirtilen rol adının korumalı bir sistem rolü olup olmadığını belirler.
    /// </summary>
    public static bool IsSystemRole(string? roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
            return false;

        return All.Any(r => string.Equals(r, roleName.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
