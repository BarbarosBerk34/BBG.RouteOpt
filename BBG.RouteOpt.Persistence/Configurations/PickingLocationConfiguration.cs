using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class PickingLocationConfiguration : IEntityTypeConfiguration<PickingLocation>
{
    public void Configure(EntityTypeBuilder<PickingLocation> builder)
    {
        builder.ToTable("PickingLocations");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.LocationCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(l => l.Aisle)
            .HasMaxLength(20);

        builder.Property(l => l.Rack)
            .HasMaxLength(20);

        builder.Property(l => l.Shelf)
            .HasMaxLength(20);

        builder.Property(l => l.Position)
            .HasMaxLength(20);

        builder.Property(l => l.Side)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(l => l.CreatedBy)
            .HasMaxLength(100);

        builder.Property(l => l.UpdatedBy)
            .HasMaxLength(100);

        // Kural: Aynı depoda lokasyon kodu benzersizliği
        builder.HasIndex(l => new { l.WarehouseId, l.LocationCode })
            .IsUnique();

        // Relationships
        builder.HasOne(l => l.Warehouse)
            .WithMany(w => w.PickingLocations)
            .HasForeignKey(l => l.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.WarehouseCell)
            .WithMany(c => c.PickingLocations)
            .HasForeignKey(l => l.WarehouseCellId)
            .OnDelete(DeleteBehavior.Restrict);

        // FR-003, BR-004, BR-005: Bir toplama noktası birden fazla ürün barındırabilir
        builder.HasMany(l => l.Products)
            .WithOne(p => p.PickingLocation)
            .HasForeignKey(p => p.PickingLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.OrderLines)
            .WithOne(ol => ol.PickingLocation)
            .HasForeignKey(ol => ol.PickingLocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
