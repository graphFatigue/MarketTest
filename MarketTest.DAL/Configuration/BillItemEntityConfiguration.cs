using MarketTest.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketTest.DAL.Configuration
{
    internal class BillItemEntityConfiguration : IEntityTypeConfiguration<BillItem>
    {
        public void Configure(EntityTypeBuilder<BillItem> builder)
        {
            builder.ToTable("bill_items");

            builder
                .HasKey(ol => new { ol.BillId, ol.ProductId });

            builder
                .Property(s => s.BillId)
                .HasColumnName("bill_id");

            builder
                .HasOne(s => s.Bill)
                .WithMany(x => x.BillItems)
                .HasForeignKey(s => s.BillId)
                .IsRequired();

            builder
                .Property(s => s.ProductId)
                .HasColumnName("product_id");

            builder
                .HasOne(s => s.Product)
                .WithMany(x => x.BillItems)
                .HasForeignKey(s => s.ProductId)
                .IsRequired();

            builder
                .Property(s => s.Quantity)
                .HasColumnName("quantity");
        }
    }
}
