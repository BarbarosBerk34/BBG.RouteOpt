using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.ToTable("OrderLines");

        builder.HasKey(ol => ol.Id);

        builder.Property(ol => ol.Quantity)
            .IsRequired();

        builder.Property(ol => ol.InitialSequence)
            .IsRequired();

        builder.Property(ol => ol.CreatedBy)
            .HasMaxLength(100);

        builder.Property(ol => ol.UpdatedBy)
            .HasMaxLength(100);

        // Kural: OrderLine başlangıç sırasını koruyacak kısıt (aynı siparişte sıra numarası tekil olmalı)
        builder.HasIndex(ol => new { ol.OrderId, ol.InitialSequence })
            .IsUnique();

        builder.HasIndex(ol => new { ol.OrderId, ol.ProductId, ol.PickingLocationId });

        // Relationships
        builder.HasOne(ol => ol.Order)
            .WithMany(o => o.OrderLines)
            .HasForeignKey(ol => ol.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ol => ol.Product)
            .WithMany(p => p.OrderLines)
            .HasForeignKey(ol => ol.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ol => ol.PickingLocation)
            .WithMany(l => l.OrderLines)
            .HasForeignKey(ol => ol.PickingLocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
