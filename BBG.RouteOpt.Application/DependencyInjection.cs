using BBG.RouteOpt.Application.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace BBG.RouteOpt.Application;

public static class DependencyInjection
{
    /// <summary>
    /// RouteOpt Application katmanı servislerini (Permission Evaluator vb.) IoC konteynerine ekler.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPermissionEvaluator, PermissionEvaluator>();

        return services;
    }
}
