using System.ComponentModel.DataAnnotations;

namespace BBG.RouteOpt.WebUI.Models.Roles;

public class RoleItemViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int UserCount { get; set; }
    public bool IsSystemRole { get; set; }
}

public class CreateRoleViewModel
{
    [Required(ErrorMessage = "Teknik rol adı zorunludur.")]
    [RegularExpression("^[a-zA-Z0-9_]+$", ErrorMessage = "Teknik rol kodu yalnızca harf, rakam ve alt çizgi içerebilir.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Teknik rol adı {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Teknik Rol Adı (Kod)")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rol görünen adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Rol görünen adı en fazla {1} karakter olabilir.")]
    [Display(Name = "Görünen Rol Adı")]
    public string DisplayName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }
}

public class EditRoleViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Teknik Rol Adı")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rol görünen adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Rol görünen adı en fazla {1} karakter olabilir.")]
    [Display(Name = "Görünen Rol Adı")]
    public string DisplayName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    public bool IsSystemRole { get; set; }
}

public class PermissionItemViewModel
{
    public string Key { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSelected { get; set; }
}

public class RolePermissionsViewModel
{
    public Guid RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string RoleDisplayName { get; set; } = string.Empty;
    public bool IsAdminRole { get; set; }

    public Dictionary<string, List<PermissionItemViewModel>> GroupedPermissions { get; set; } = new();

    /// <summary>
    /// Form post edildiğinde seçilen yetki anahtarlarının listesi.
    /// </summary>
    public List<string> SelectedPermissions { get; set; } = new();
}
