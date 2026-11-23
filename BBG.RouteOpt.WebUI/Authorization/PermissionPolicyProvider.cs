using BBG.RouteOpt.Application.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace BBG.RouteOpt.WebUI.Authorization;

/// <summary>
/// İstenen yetki anahtarları için dinamik olarak Authorization Policy üreten sağlayıcı.
/// Mevcut varsayılan policy yapılandırmasını bozmaz, dinamik permission taleplerini karşılar.
/// </summary>
public class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public const string PolicyPrefix = "Permission:";

    public PermissionPolicyProvider(IOptions<AuthorizationOptions> options) : base(options)
    {
    }

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        // 1. Standart/mevcut policy varsa önce onu kontrol et
        var existingPolicy = await base.GetPolicyAsync(policyName);
        if (existingPolicy != null)
            return existingPolicy;

        // 2. Permission ön eki veya katalog kontrolü
        string permissionKey = policyName;
        if (policyName.StartsWith(PolicyPrefix, StringComparison.OrdinalIgnoreCase))
        {
            permissionKey = policyName[PolicyPrefix.Length..];
        }

        if (PermissionCatalog.IsValid(permissionKey))
        {
            var policy = new AuthorizationPolicyBuilder();
            policy.RequireAuthenticatedUser();
            policy.AddRequirements(new PermissionRequirement(permissionKey));
            return policy.Build();
        }

        return null;
    }
}
