using BBG.RouteOpt.Application.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace BBG.RouteOpt.WebUI.Authorization;

/// <summary>
/// PermissionRequirement gereksinimini IPermissionEvaluator servisini kullanarak doğrulayan handler.
/// </summary>
public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionEvaluator _permissionEvaluator;

    public PermissionAuthorizationHandler(IPermissionEvaluator permissionEvaluator)
    {
        _permissionEvaluator = permissionEvaluator;
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (_permissionEvaluator.HasPermission(context.User, requirement.Permission))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
