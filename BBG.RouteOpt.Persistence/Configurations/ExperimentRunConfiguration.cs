using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class ExperimentRunConfiguration : IEntityTypeConfiguration<ExperimentRun>
{
    public void Configure(EntityTypeBuilder<ExperimentRun> builder)
    {
        builder.ToTable("ExperimentRuns");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.AlgorithmVersion)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.InputSnapshotJson)
            .IsRequired()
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

        // Kural: Her senaryoda iterasyon (run number) benzersizliği
        builder.HasIndex(r => new { r.ExperimentScenarioId, r.RunNumber })
            .IsUnique();

        builder.HasIndex(r => r.ExecutedAt);
        builder.HasIndex(r => r.Status);

        // Relationships
        builder.HasOne(r => r.Scenario)
            .WithMany(s => s.Runs)
            .HasForeignKey(r => r.ExperimentScenarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Results)
            .WithOne(res => res.ExperimentRun)
            .HasForeignKey(res => res.ExperimentRunId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
