using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EducationCenter.Infrastructure.Persistence;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var apiRoot = Path.Combine(Directory.GetCurrentDirectory(), "..", "EducationCenter.API");
        if (!Directory.Exists(apiRoot))
            apiRoot = Directory.GetCurrentDirectory();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiRoot)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=localhost;Database=EducationCenter;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True";

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        DatabaseProviderExtensions.ConfigureProvider(optionsBuilder, connectionString);
        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
