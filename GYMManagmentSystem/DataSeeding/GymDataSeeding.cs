
using GYMManagmentSystem.Context;
using GYMManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GYMManagmentSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(
            GymDbContext dbContext,
            string SeedFolderPath,
            ILogger logger,
            CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>(
                        "plans.json", SeedFolderPath);

                    if (plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans);

                        logger.LogInformation(
                            $"Seeded {plans.Count} plans in RAM");
                    }
                }

                if (dbContext.ChangeTracker.HasChanges())
                {
                    await dbContext.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym Seeding Has Failed");
                throw;
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(
            string jsonFileName,
            string FolderPath)
        {
            var filePath = Path.Combine(FolderPath, jsonFileName);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Seed File Not Found");
            }

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options)
                   ?? new List<T>();
        }
    }
}
