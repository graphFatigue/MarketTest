using MarketTest.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketTest.DAL.Configuration
{
    internal class BillEntityConfiguration : IEntityTypeConfiguration<Bill>
    {
        public void Configure(EntityTypeBuilder<Bill> builder)
        {
            builder.ToTable("bills");

            builder
                .HasKey(c => c.Id);

            builder
                .Property(c => c.Id)
                .HasColumnName("bill_id");

            builder
                .Property(s => s.TotalSum)
                .HasColumnName("total_sum");

            builder
                .Property(s => s.Number)
                .HasColumnName("number");

            builder
                .Property(s => s.ClientId)
                .HasColumnName("client_id");

            builder
                .Property(s => s.CheckoutDate)
                .HasColumnName("checkout_date");

            builder
                .HasOne(s => s.Client)
                .WithMany(x => x.Bills)
                .HasForeignKey(s => s.ClientId)
                .IsRequired();
        }
    }
}
