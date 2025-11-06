using MarketTest.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketTest.DAL.Configuration
{
    internal class ClientEntityConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder
                .HasKey(c => c.Id);

            builder
                .Property(c => c.Id)
                .HasColumnName("client_id");

            builder
                .Property(c => c.FirstName)
                .HasMaxLength(120)
                .HasColumnType("varchar(120)")
                .HasColumnName("first_name")
                .IsRequired();

            builder
                .Property(c => c.LastName)
                .HasMaxLength(120)
                .HasColumnType("varchar(120)")
                .HasColumnName("last_name")
                .IsRequired();

            builder
                .Property(c => c.Patronymic)
                .HasMaxLength(120)
                .HasColumnType("varchar(120)")
                .HasColumnName("patronymic");

            builder
                .Property(s => s.BirthDate)
                .HasColumnName("birth_date");

            builder
                .Property(s => s.RegistrationDate)
                .HasColumnName("registration_date");
        }
    }
}
