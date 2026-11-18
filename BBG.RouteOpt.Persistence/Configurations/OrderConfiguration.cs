using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(o => o.Notes)
            .HasMaxLength(500);

        builder.Property(o => o.CreatedBy)
            .HasMaxLength(100);

        builder.Property(o => o.UpdatedBy)
            .HasMaxLength(100);

        // Eş zamanlı işlem çakışmalarını veri tabanında yakalamak için satır sürümü (RowVersion)
        builder.Property(o => o.RowVersion)
            .IsRowVersion();

        // Unique sipariş numarası
        builder.HasIndex(o => o.OrderNumber)
            .IsUnique();

        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.WarehouseId);
        builder.HasIndex(o => o.CompletedByUserId);

        // Relationships
        builder.HasOne(o => o.Warehouse)
            .WithMany(w => w.Orders)
            .HasForeignKey(o => o.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.OrderLines)
            .WithOne(ol => ol.Order)
            .HasForeignKey(ol => ol.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // BR-021: Tamamlanan sipariş silinse/arşivlense dahi geçmiş optimizasyon sonuçlarının kaybolmasını engelle
        builder.HasMany(o => o.OptimizationRuns)
            .WithOne(r => r.Order)
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
