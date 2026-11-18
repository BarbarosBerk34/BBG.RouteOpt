using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class OptimizationRunConfiguration : IEntityTypeConfiguration<OptimizationRun>
{
    public void Configure(EntityTypeBuilder<OptimizationRun> builder)
    {
        builder.ToTable("OptimizationRuns");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.AlgorithmVersion)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.InputSnapshotJson)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(r => r.ParametersJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(r => r.ErrorMessage)
            .HasMaxLength(1000);

        builder.Property(r => r.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(r => r.CreatedBy)
            .HasMaxLength(100);

        builder.Property(r => r.UpdatedBy)
            .HasMaxLength(100);

        builder.HasIndex(r => r.OrderId);
        builder.HasIndex(r => r.WarehouseId);
        builder.HasIndex(r => r.ExecutedAt);
        builder.HasIndex(r => r.Status);

        // Kural: Geçmiş optimizasyon sonuçlarının cascade delete ile kaybolmasını önle
        builder.HasOne(r => r.Order)
            .WithMany(o => o.OptimizationRuns)
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Warehouse)
            .WithMany(w => w.OptimizationRuns)
            .HasForeignKey(r => r.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Results)
            .WithOne(res => res.OptimizationRun)
            .HasForeignKey(res => res.OptimizationRunId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
