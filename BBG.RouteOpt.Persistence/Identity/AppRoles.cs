namespace BBG.RouteOpt.Persistence.Identity;

/// <summary>
/// Sistemde tanımlı standart rolleri merkezi ve tekrar kullanılabilir biçimde barındırır.
/// </summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string WarehouseManager = "WarehouseManager";
    public const string Researcher = "Researcher";
    public const string Picker = "Picker";

    /// <summary>
    /// Sistemin tüm başlangıç rollerini içeren salt okunur koleksiyon.
    /// </summary>
    public static readonly IReadOnlyList<string> All = new[]
    {
        Admin,
        WarehouseManager,
        Researcher,
        Picker
    };
}
