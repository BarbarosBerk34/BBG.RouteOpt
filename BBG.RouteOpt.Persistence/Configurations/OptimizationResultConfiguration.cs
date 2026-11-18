using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class OptimizationResultConfiguration : IEntityTypeConfiguration<OptimizationResult>
{
    public void Configure(EntityTypeBuilder<OptimizationResult> builder)
    {
        builder.ToTable("OptimizationResults");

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

        builder.Property(res => res.CreatedBy)
            .HasMaxLength(100);

        builder.Property(res => res.UpdatedBy)
            .HasMaxLength(100);

        // Kural: Her çalıştırmada bir algoritma türünün tekil olması (InitialOrder, NN, NN+2Opt)
        builder.HasIndex(res => new { res.OptimizationRunId, res.AlgorithmType })
            .IsUnique();

        // Relationship
        builder.HasOne(res => res.OptimizationRun)
            .WithMany(run => run.Results)
            .HasForeignKey(res => res.OptimizationRunId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
