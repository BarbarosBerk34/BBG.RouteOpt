using System.Security.Claims;

namespace BBG.RouteOpt.Application.Authorization;

/// <summary>
/// SiteFlow mimari yaklaşımı doğrultusunda permission claim değerlendirme servisi.
/// Admin rolü tüm geçerli katalog yetkilerinden otomatik geçer (Admin Full Bypass).
/// Diğer kullanıcılar RoleClaim üzerinden gelen "permission" claim'leri ile değerlendirilir.
/// </summary>
public class PermissionEvaluator : IPermissionEvaluator
{
    public bool HasPermission(ClaimsPrincipal? user, string? permissionKey)
    {
        if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
            return false;

        if (string.IsNullOrWhiteSpace(permissionKey))
            return false;

        var normalizedKey = permissionKey.Trim();

        // Katalogda tanımlı olmayan yetkiler doğrudan reddedilir
        if (!PermissionCatalog.IsValid(normalizedKey))
            return false;

        // Pasif kullanıcı güvenlik kontrolü
        var isActiveClaim = user.FindFirst(CustomClaimTypes.IsActive);
        if (isActiveClaim != null && string.Equals(isActiveClaim.Value, "False", StringComparison.OrdinalIgnoreCase))
            return false;

        // Admin rolü için tüm katalog yetkileri geçerlidir (Admin Bypass)
        if (user.IsInRole(SystemRoles.Admin))
            return true;

        // Normal kullanıcılar için "permission" claim kontrolü
        return user.Claims.Any(c =>
            string.Equals(c.Type, CustomClaimTypes.Permission, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(c.Value, normalizedKey, StringComparison.OrdinalIgnoreCase));
    }

    public bool HasPermission(IEnumerable<Claim>? claims, string? permissionKey)
    {
        if (claims == null || string.IsNullOrWhiteSpace(permissionKey))
            return false;

        var normalizedKey = permissionKey.Trim();

        if (!PermissionCatalog.IsValid(normalizedKey))
            return false;

        var claimList = claims as IList<Claim> ?? claims.ToList();

        // Pasif kullanıcı kontrolü
        var isActiveClaim = claimList.FirstOrDefault(c =>
            string.Equals(c.Type, CustomClaimTypes.IsActive, StringComparison.OrdinalIgnoreCase));
        if (isActiveClaim != null && string.Equals(isActiveClaim.Value, "False", StringComparison.OrdinalIgnoreCase))
            return false;

        // Admin rol kontrolü
        var isAdmin = claimList.Any(c =>
            (c.Type == ClaimTypes.Role || c.Type == "role") &&
            string.Equals(c.Value, SystemRoles.Admin, StringComparison.OrdinalIgnoreCase));

        if (isAdmin)
            return true;

        return claimList.Any(c =>
            string.Equals(c.Type, CustomClaimTypes.Permission, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(c.Value, normalizedKey, StringComparison.OrdinalIgnoreCase));
    }
}
