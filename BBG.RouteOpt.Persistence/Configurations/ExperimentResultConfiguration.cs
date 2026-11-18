using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class ExperimentResultConfiguration : IEntityTypeConfiguration<ExperimentResult>
{
    public void Configure(EntityTypeBuilder<ExperimentResult> builder)
    {
        builder.ToTable("ExperimentResults");

        builder.HasKey(res => res.Id);

        builder.Property(res => res.AlgorithmType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(res => res.VisitSequenceJson)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(res => res.RoutePathJson)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(res => res.MetricsJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(res => res.CreatedBy)
            .HasMaxLength(100);

        builder.Property(res => res.UpdatedBy)
            .HasMaxLength(100);

        // Kural: Her deney iterasyonunda bir algoritma türünün tekil olması
        builder.HasIndex(res => new { res.ExperimentRunId, res.AlgorithmType })
            .IsUnique();

        // Relationship
        builder.HasOne(res => res.ExperimentRun)
            .WithMany(run => run.Results)
            .HasForeignKey(res => res.ExperimentRunId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
