using EducationCenter.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EducationCenter.Infrastructure.Persistence;

public class DatabaseInitializer(
    IServiceScopeFactory scopeFactory,
    ILogger<DatabaseInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var finance = scope.ServiceProvider.GetRequiredService<IFinanceService>();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var resetDb = config.GetValue("Seed:ResetDatabase", false);

            logger.LogInformation("Running database migrations...");
            await db.Database.MigrateAsync(cancellationToken);
            logger.LogInformation("Seeding database...");
            await DbSeeder.SeedAsync(db, finance, resetDb);
            logger.LogInformation("Database initialization complete.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database initialization failed. Static files and /health still work; API calls may fail.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
