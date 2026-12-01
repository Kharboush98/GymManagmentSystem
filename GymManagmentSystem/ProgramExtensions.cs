using GymManagmentSystem.Contexts;
using GymManagmentSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pendingMigration = (await dbcontext.Database.GetPendingMigrationsAsync()).ToList();

            if(pendingMigration.Count > 0)
            {
                logger.LogInformation($"Applying {pendingMigration.Count} Pending Migrations");
                await dbcontext.Database.MigrateAsync();
            }

            var SeedPath = Path.Combine(app.Environment.ContentRootPath , "wwwroot" , "Files");
            await GymDataSeeding.SeedAsync(dbcontext, SeedPath, logger);
        }
    }
}
