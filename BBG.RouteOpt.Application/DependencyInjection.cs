using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Application.Graph;
using Microsoft.Extensions.DependencyInjection;

namespace BBG.RouteOpt.Application;

public static class DependencyInjection
{
    /// <summary>
    /// RouteOpt Application katmanı servislerini (Permission Evaluator, Graph Builder vb.) IoC konteynerine ekler.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPermissionEvaluator, PermissionEvaluator>();
        services.AddSingleton<IWarehouseGraphBuilder, WarehouseGraphBuilder>();

        return services;
    }
}
