using MarketTest.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketTest.DAL.Configuration
{
    internal class ProductEntityConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("products");

            builder
                .HasKey(c => c.Id);

            builder
                .Property(c => c.Id)
                .HasColumnName("product_id");

            builder
                .Property(c => c.Name)
                .HasMaxLength(120)
                .HasColumnType("varchar(120)")
                .HasColumnName("name")
                .IsRequired();

            builder
                .Property(c => c.Category)
                .HasMaxLength(120)
                .HasColumnType("varchar(120)")
                .HasColumnName("category")
                .IsRequired();

            builder
                .Property(c => c.Article)
                .HasMaxLength(120)
                .HasColumnType("varchar(120)")
                .HasColumnName("article")
                .IsRequired();

            builder
                .Property(s => s.Price)
                .HasColumnName("price");
        }
    }
}
