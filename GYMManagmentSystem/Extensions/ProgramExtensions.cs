
using GYMManagmentSystem.Context;
using GYMManagmentSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GYMManagmentSystem.Extensions
{
    public static class ProgramExtensions
    {
        public static async Task MigrationAndSeedAsync(
            this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<GymDbContext>();

            var logger = scope.ServiceProvider
                .GetRequiredService<ILogger<Program>>();

            // Check pending migrations
            var pending = (await dbContext.Database
                .GetPendingMigrationsAsync()).ToList();

            if (pending.Count > 0)
            {
                logger.LogInformation(
                    $"Apply Pending Migration With Count: {pending.Count}");

                await dbContext.Database.MigrateAsync();
            }

            // Seed data
            var folderSeedPath = Path.Combine(
                app.Environment.ContentRootPath,
                "wwwroot",
                "files");

            await GymDataSeeding.SeedAsync(
                dbContext,
                folderSeedPath,
                logger);
        }
    }
}
