using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagmentSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbcontext , string SeedFilespath, ILogger logger , CancellationToken ct = default)
        {

            try
            {
                if (!await dbcontext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", SeedFilespath);

                    if (plans.Count > 0)
                    {
                        dbcontext.Plans.AddRange(plans);
                        logger.LogInformation($"Seeded {plans.Count} plans");
                    }
                }

                if (dbcontext.ChangeTracker.HasChanges())
                    await dbcontext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym Data Seeding failed");
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string fileName , string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if(!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed data file not found: {filePath}");
            }


            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());


            return JsonSerializer.Deserialize<List<T>>(data , options);
        }
    }
}
