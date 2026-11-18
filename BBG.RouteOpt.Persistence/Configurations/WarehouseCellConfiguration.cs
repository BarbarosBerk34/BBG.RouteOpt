using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class WarehouseCellConfiguration : IEntityTypeConfiguration<WarehouseCell>
{
    public void Configure(EntityTypeBuilder<WarehouseCell> builder)
    {
        builder.ToTable("WarehouseCells");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.CellType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(c => c.CreatedBy)
            .HasMaxLength(100);

        builder.Property(c => c.UpdatedBy)
            .HasMaxLength(100);

        // Kural: Aynı depo içerisinde satır ve sütun koordinatlarının benzersizliği
        builder.HasIndex(c => new { c.WarehouseId, c.Row, c.Column })
            .IsUnique();

        // Relationships
        builder.HasOne(c => c.Warehouse)
            .WithMany(w => w.Cells)
            .HasForeignKey(c => c.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.PickingLocations)
            .WithOne(l => l.WarehouseCell)
            .HasForeignKey(l => l.WarehouseCellId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
