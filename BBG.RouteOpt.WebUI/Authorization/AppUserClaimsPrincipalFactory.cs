using System.Security.Claims;
using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace BBG.RouteOpt.WebUI.Authorization;

/// <summary>
/// AppUser kullanıcı ve rol bilgileriyle ClaimsIdentity oluşturan özelleştirilmiş fabrika sınıfı.
/// Tam ad (FullName) ve aktiflik durumu (IsActive) iddialarını oturum kimliğine ekler.
/// </summary>
public class AppUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
{
    public AppUserClaimsPrincipalFactory(
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        IOptions<IdentityOptions> optionsAccessor)
        : base(userManager, roleManager, optionsAccessor)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        if (!string.IsNullOrWhiteSpace(user.FullName))
        {
            identity.AddClaim(new Claim(CustomClaimTypes.FullName, user.FullName));
            identity.AddClaim(new Claim(ClaimTypes.GivenName, user.FullName));
        }

        identity.AddClaim(new Claim(CustomClaimTypes.IsActive, user.IsActive ? "True" : "False"));

        return identity;
    }
}
