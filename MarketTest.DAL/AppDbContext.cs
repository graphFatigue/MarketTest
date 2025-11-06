using MarketTest.DAL.Configuration;
using MarketTest.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketTest.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        static AppDbContext()
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BillEntityConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BillItemEntityConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClientEntityConfiguration).Assembly);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductEntityConfiguration).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Bill>? Bills { get; set; }
        public DbSet<BillItem>? BillItems { get; set; }
        public DbSet<Client>? Clients { get; set; }
        public DbSet<Product>? Products { get; set; }
    }
}
