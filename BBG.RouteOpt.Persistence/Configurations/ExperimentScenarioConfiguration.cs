using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class ExperimentScenarioConfiguration : IEntityTypeConfiguration<ExperimentScenario>
{
    public void Configure(EntityTypeBuilder<ExperimentScenario> builder)
    {
        builder.ToTable("ExperimentScenarios");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Description)
            .HasMaxLength(500);

        builder.Property(s => s.ParametersJson)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(s => s.CreatedBy)
            .HasMaxLength(100);

        builder.Property(s => s.UpdatedBy)
            .HasMaxLength(100);

        builder.HasIndex(s => s.Name);
        builder.HasIndex(s => s.WarehouseId);
        builder.HasIndex(s => s.WarehouseTemplateId);

        // Relationships
        builder.HasOne(s => s.Warehouse)
            .WithMany(w => w.ExperimentScenarios)
            .HasForeignKey(s => s.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.WarehouseTemplate)
            .WithMany(t => t.ExperimentScenarios)
            .HasForeignKey(s => s.WarehouseTemplateId)
            .OnDelete(DeleteBehavior.SetNull);

        // Kural: Deney sonuçlarının cascade delete ile kaybolmasını önle
        builder.HasMany(s => s.Runs)
            .WithOne(r => r.Scenario)
            .HasForeignKey(r => r.ExperimentScenarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
