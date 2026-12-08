using BBG.RouteOpt.Application.Authorization;
using BBG.RouteOpt.Application.Graph;
using BBG.RouteOpt.Application.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace BBG.RouteOpt.Application;

public static class DependencyInjection
{
    /// <summary>
    /// RouteOpt Application katmanı servislerini (Permission Evaluator, Graph Builder, Routing motorları vb.) IoC konteynerine ekler.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPermissionEvaluator, PermissionEvaluator>();
        services.AddSingleton<IWarehouseGraphBuilder, WarehouseGraphBuilder>();
        services.AddSingleton<IDijkstraShortestPathService, DijkstraShortestPathService>();
        services.AddSingleton<IDistanceMatrixService, DistanceMatrixService>();
        services.AddSingleton<IRoutePathEvaluator, DynamicProgrammingRouteEvaluator>();
        services.AddSingleton<IRouteOptimizationService, RouteOptimizationService>();

        return services;
    }
}
