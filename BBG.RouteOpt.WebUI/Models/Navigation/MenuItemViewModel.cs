namespace BBG.RouteOpt.WebUI.Models.Navigation;

/// <summary>
/// RouteOpt navigasyon menü elemanı modeli.
/// İleride ASP.NET Core Identity ve Permission bazlı dinamik filtrelemeyi destekleyecek şekilde tasarlanmıştır.
/// </summary>
public class MenuItemViewModel
{
    public string Title { get; set; } = string.Empty;
    public string? Action { get; set; }
    public string? Controller { get; set; }
    public object? RouteValues { get; set; }
    public string? Icon { get; set; }

    /// <summary>
    /// İleride permission/yetki kontrolü aşamasında kullanılacak izin anahtarı.
    /// </summary>
    public string? RequiredPermission { get; set; }

    public List<MenuItemViewModel> Children { get; set; } = new();

    public bool HasChildren => Children != null && Children.Count > 0;
}

/// <summary>
/// Sidebar menü grubu (örneğin Ana Menü, Operasyon & Depo, Optimizasyon & Deney, vb.)
/// </summary>
public class MenuGroupViewModel
{
    public string? Header { get; set; }
    public List<MenuItemViewModel> Items { get; set; } = new();
}
