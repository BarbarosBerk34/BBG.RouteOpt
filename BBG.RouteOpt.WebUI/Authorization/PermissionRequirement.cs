using Microsoft.AspNetCore.Authorization;

namespace BBG.RouteOpt.WebUI.Authorization;

/// <summary>
/// Belirli bir izni (permission) gerektiren authorization gereksinimi.
/// </summary>
public class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirement(string permission)
    {
        Permission = permission ?? throw new ArgumentNullException(nameof(permission));
    }
}
