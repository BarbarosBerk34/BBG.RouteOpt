using BBG.RouteOpt.Application.Common;
using BBG.RouteOpt.Application.Graph;
using BBG.RouteOpt.Application.Optimizations;
using BBG.RouteOpt.Application.Orders;
using BBG.RouteOpt.Application.PickingLocations;
using BBG.RouteOpt.Application.Products;
using BBG.RouteOpt.Application.Warehouses;
using BBG.RouteOpt.Application.WarehouseLayouts;
using BBG.RouteOpt.Persistence.Context;
using BBG.RouteOpt.Persistence.Identity;
using BBG.RouteOpt.Persistence.Seeding;
using BBG.RouteOpt.Persistence.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BBG.RouteOpt.Persistence;

public static class DependencyInjection
{
    /// <summary>
    /// RouteOpt Persistence katmanı servislerini, DbContext'i ve ASP.NET Core Identity altyapısını IoC konteynerine kaydeder.
    /// </summary>
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\mssqllocaldb;Database=RouteOptDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

        services.AddDbContext<RouteOptDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(RouteOptDbContext).Assembly.FullName);
            }));

        services.AddIdentity<AppUser, AppRole>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
            options.User.RequireUniqueEmail = false;
            options.SignIn.RequireConfirmedAccount = false;
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<RouteOptDbContext>()
        .AddDefaultTokenProviders();

        // Application persistence services
        services.AddScoped<IWarehouseService, WarehouseService>();
        services.AddScoped<IWarehouseLayoutService, WarehouseLayoutService>();
        services.AddScoped<IPickingLocationService, PickingLocationService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IWarehouseGraphService, WarehouseGraphService>();
        services.AddScoped<IOptimizationPersistenceService, OptimizationPersistenceService>();
        services.AddScoped<IDemoDataSeeder, DemoDataSeeder>();

        return services;
    }
}
