using BBG.RouteOpt.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BBG.RouteOpt.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.WarehouseId)
            .IsRequired();

        builder.Property(p => p.PickingLocationId)
            .IsRequired();

        builder.Property(p => p.Sku)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Barcode)
            .HasMaxLength(50);

        builder.Property(p => p.Description)
            .HasMaxLength(500);

        builder.Property(p => p.Category)
            .HasMaxLength(100);

        builder.Property(p => p.CreatedBy)
            .HasMaxLength(100);

        builder.Property(p => p.UpdatedBy)
            .HasMaxLength(100);

        // FR-003, BR-004: Aynı depoda ürün SKU'su tekil olmalıdır
        builder.HasIndex(p => new { p.WarehouseId, p.Sku })
            .IsUnique();

        builder.HasIndex(p => p.PickingLocationId);

        // Relationships
        // Depo silinirken ürünler korunur
        builder.HasOne(p => p.Warehouse)
            .WithMany(w => w.Products)
            .HasForeignKey(p => p.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        // FR-003: Her ürün depoda tam olarak 1 PickingLocation ile ilişkilidir
        // Bir lokasyonda birden fazla ürün bulunabilir (N Product : 1 PickingLocation)
        // Lokasyon silinmeye çalışıldığında ürün varsa engellenir (Restrict)
        // Ürün silindiğinde PickingLocation kaydı silinmez
        builder.HasOne(p => p.PickingLocation)
            .WithMany(l => l.Products)
            .HasForeignKey(p => p.PickingLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Sipariş satırlarında yer alan ürünler silinemez (veri bütünlüğü)
        builder.HasMany(p => p.OrderLines)
            .WithOne(ol => ol.Product)
            .HasForeignKey(ol => ol.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
