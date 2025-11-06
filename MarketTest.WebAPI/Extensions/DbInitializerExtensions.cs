using MarketTest.DAL;
using MarketTest.DAL.Seed;
using Microsoft.EntityFrameworkCore;

namespace MarketTest.WebAPI.Extensions
{
    public static class DbInitializerExtensions
    {
        public static async Task MigrateAndSeedAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

            try
            {
                var context = services.GetRequiredService<AppDbContext>();

                await context.Database.MigrateAsync();

                await DataSeeder.SeedAsync(context);

                logger.LogInformation("Database migration and seeding completed.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while migrating or seeding the database.");
                throw;
            }
        }

        public static Task MigrateAndSeedAsync(this WebApplication app)
            => app != null ? ((IApplicationBuilder)app).MigrateAndSeedAsync() : throw new InvalidOperationException();
    }
}
