using System.Security.Claims;

namespace BBG.RouteOpt.Application.Authorization;

/// <summary>
/// Kullanıcının veya claim listesinin belirli bir izne sahip olup olmadığını denetleyen değerlendirici arayüzü.
/// </summary>
public interface IPermissionEvaluator
{
    /// <summary>
    /// Belirtilen kimlik sahibinin verilen yetkiye sahip olup olmadığını doğrular.
    /// Admin rolü tüm katalog izinlerine erişebilir.
    /// </summary>
    bool HasPermission(ClaimsPrincipal? user, string? permissionKey);

    /// <summary>
    /// Verilen claim koleksiyonu ve roller üzerinden yetki kontrolü yapar.
    /// </summary>
    bool HasPermission(IEnumerable<Claim>? claims, string? permissionKey);
}
