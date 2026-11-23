using BBG.RouteOpt.Domain.Entities;
using BBG.RouteOpt.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BBG.RouteOpt.Persistence.Context;

/// <summary>
/// RouteOpt veri tabanı bağlamı.
/// ASP.NET Core Identity ve uygulama domain entity'lerini tek bir DbContext üzerinde yönetir.
/// </summary>
public class RouteOptDbContext(DbContextOptions<RouteOptDbContext> options) : IdentityDbContext<
    AppUser,
    AppRole,
    Guid,
    IdentityUserClaim<Guid>,
    IdentityUserRole<Guid>,
    IdentityUserLogin<Guid>,
    IdentityRoleClaim<Guid>,
    IdentityUserToken<Guid>>(options)
{
    public DbSet<WarehouseTemplate> WarehouseTemplates => Set<WarehouseTemplate>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<WarehouseCell> WarehouseCells => Set<WarehouseCell>();
    public DbSet<PickingLocation> PickingLocations => Set<PickingLocation>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<OptimizationRun> OptimizationRuns => Set<OptimizationRun>();
    public DbSet<OptimizationResult> OptimizationResults => Set<OptimizationResult>();
    public DbSet<ExperimentScenario> ExperimentScenarios => Set<ExperimentScenario>();
    public DbSet<ExperimentRun> ExperimentRuns => Set<ExperimentRun>();
    public DbSet<ExperimentResult> ExperimentResults => Set<ExperimentResult>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Kural: Varsayılan 'AspNet' tablo öneklerini kullanma, belirtilen tablo isimlerini ata
        builder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users");
            entity.Property(u => u.FullName).HasMaxLength(150).IsRequired();
            entity.Property(u => u.IsActive).IsRequired().HasDefaultValue(true);
        });

        builder.Entity<AppRole>(entity =>
        {
            entity.ToTable("Roles");
            entity.Property(r => r.DisplayName).HasMaxLength(100).IsRequired();
            entity.Property(r => r.Description).HasMaxLength(500);
        });

        builder.Entity<IdentityUserRole<Guid>>(entity =>
        {
            entity.ToTable("UserRoles");
        });

        builder.Entity<IdentityUserClaim<Guid>>(entity =>
        {
            entity.ToTable("UserClaims");
        });

        builder.Entity<IdentityUserLogin<Guid>>(entity =>
        {
            entity.ToTable("UserLogins");
        });

        builder.Entity<IdentityUserToken<Guid>>(entity =>
        {
            entity.ToTable("UserTokens");
        });

        builder.Entity<IdentityRoleClaim<Guid>>(entity =>
        {
            entity.ToTable("RoleClaims");
        });

        // Fluent API konfigürasyonlarını otomatik uygula
        builder.ApplyConfigurationsFromAssembly(typeof(RouteOptDbContext).Assembly);

        // Başlangıç rolleri, kullanıcıları ve RoleClaim izinlerini tohumla (seed)
        IdentitySeedData.SeedIdentityData(builder);
    }
}
