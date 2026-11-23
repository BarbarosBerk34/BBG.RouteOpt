using Microsoft.AspNetCore.Authorization;

namespace BBG.RouteOpt.WebUI.Authorization;

/// <summary>
/// Controller veya action seviyesinde yetki tabanlı yetkilendirme kontrolü sağlayan öznitelik (attribute).
/// Örnek kullanım: [HasPermission(Permissions.Users.View)]
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permission) : base(policy: permission)
    {
    }
}
