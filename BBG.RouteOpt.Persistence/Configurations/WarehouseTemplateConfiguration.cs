using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class WarehouseTemplateConfiguration : IEntityTypeConfiguration<WarehouseTemplate>
{
    public void Configure(EntityTypeBuilder<WarehouseTemplate> builder)
    {
        builder.ToTable("WarehouseTemplates");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(t => t.Description)
            .HasMaxLength(500);

        builder.Property(t => t.LayoutConfigJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(t => t.CreatedBy)
            .HasMaxLength(100);

        builder.Property(t => t.UpdatedBy)
            .HasMaxLength(100);

        // Unique index
        builder.HasIndex(t => t.Code)
            .IsUnique();

        // Relationships
        builder.HasMany(t => t.Warehouses)
            .WithOne(w => w.WarehouseTemplate)
            .HasForeignKey(w => w.WarehouseTemplateId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(t => t.ExperimentScenarios)
            .WithOne(s => s.WarehouseTemplate)
            .HasForeignKey(s => s.WarehouseTemplateId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
