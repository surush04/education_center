using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Persistence;

public static class DatabaseProviderExtensions
{
    public static bool IsSqlServerConnection(string connectionString) =>
        connectionString.Contains("Server=", StringComparison.OrdinalIgnoreCase)
        || connectionString.Contains("Data Source=tcp:", StringComparison.OrdinalIgnoreCase)
        || connectionString.Contains("database.windows.net", StringComparison.OrdinalIgnoreCase);

    public static void ConfigureProvider(DbContextOptionsBuilder options, string connectionString)
    {
        if (IsSqlServerConnection(connectionString))
            options.UseSqlServer(connectionString, sql => sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
        else
            options.UseSqlite(connectionString);
    }
}
