namespace BBG.RouteOpt.Application.Authorization;

/// <summary>
/// RouteOpt özel claim tipi sabitleri.
/// </summary>
public static class CustomClaimTypes
{
    /// <summary>
    /// Rol ve kullanıcı yetkilerini temsil eden claim tipi.
    /// </summary>
    public const string Permission = "permission";

    /// <summary>
    /// Kullanıcı tam adı claim tipi.
    /// </summary>
    public const string FullName = "fullname";

    /// <summary>
    /// Kullanıcının aktiflik durumu claim tipi.
    /// </summary>
    public const string IsActive = "is_active";
}
