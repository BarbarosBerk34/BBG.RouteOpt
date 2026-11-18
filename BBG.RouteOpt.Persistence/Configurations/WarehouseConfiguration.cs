using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(w => w.Description)
            .HasMaxLength(500);

        builder.Property(w => w.CreatedBy)
            .HasMaxLength(100);

        builder.Property(w => w.UpdatedBy)
            .HasMaxLength(100);

        // Unique index
        builder.HasIndex(w => w.Code)
            .IsUnique();

        // Relationships
        builder.HasOne(w => w.WarehouseTemplate)
            .WithMany(t => t.Warehouses)
            .HasForeignKey(w => w.WarehouseTemplateId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(w => w.Cells)
            .WithOne(c => c.Warehouse)
            .HasForeignKey(c => c.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(w => w.PickingLocations)
            .WithOne(l => l.Warehouse)
            .HasForeignKey(l => l.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.Products)
            .WithOne(p => p.Warehouse)
            .HasForeignKey(p => p.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.Orders)
            .WithOne(o => o.Warehouse)
            .HasForeignKey(o => o.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.OptimizationRuns)
            .WithOne(r => r.Warehouse)
            .HasForeignKey(r => r.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.ExperimentScenarios)
            .WithOne(s => s.Warehouse)
            .HasForeignKey(s => s.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
