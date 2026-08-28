using System.Text.Json.Serialization;
using EducationCenter.Application.Interfaces;
using EducationCenter.Infrastructure;
using EducationCenter.Infrastructure.Persistence;
using EducationCenter.Infrastructure.Services;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

EnsureDataDirectories();
var databaseConnectionString = EnsureDatabaseConnectionString();
if (databaseConnectionString is not null)
    RestoreSeedDatabaseIfNeeded(databaseConnectionString);

if (args.Contains("--bootstrap-database"))
{
    await RunDatabaseBootstrapAsync(args);
    return;
}

var webRootPath = Environment.GetEnvironmentVariable("WEBROOT_PATH");
if (!string.IsNullOrWhiteSpace(webRootPath))
    Directory.CreateDirectory(Path.Combine(webRootPath, "uploads", "teachers"));

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = string.IsNullOrWhiteSpace(webRootPath) ? null : webRootPath
});

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 10 * 1024 * 1024;
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartHeadersLengthLimit = int.MaxValue;
});
builder.Services.Configure<KestrelServerOptions>(options =>
{
    options.Limits.MaxRequestBodySize = 10 * 1024 * 1024;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? Array.Empty<string>();
allowedOrigins = allowedOrigins.Where(o => !string.IsNullOrWhiteSpace(o)).Distinct().ToArray();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
        else if (builder.Environment.IsDevelopment())
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        }
        else if (builder.Environment.IsProduction())
        {
            policy.SetIsOriginAllowed(origin =>
                    !string.IsNullOrWhiteSpace(origin)
                    && (origin.Contains("onrender.com", StringComparison.OrdinalIgnoreCase)
                        || origin.Contains("localhost", StringComparison.OrdinalIgnoreCase)
                        || origin.Contains("127.0.0.1", StringComparison.OrdinalIgnoreCase)))
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
        else
        {
            policy.SetIsOriginAllowed(_ => false);
        }
    });
});

var app = builder.Build();

var (dbReady, dbError) = await InitializeDatabaseAsync(app);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");

var adminRoot = ResolvePath("ADMIN_ROOT", app.Environment, "admin");
var websiteRoot = ResolvePath("WEBSITE_ROOT", app.Environment, "website");

Console.WriteLine($"[Startup] ContentRoot={app.Environment.ContentRootPath}");
Console.WriteLine($"[Startup] AdminRoot={(adminRoot ?? "NOT FOUND")}");
Console.WriteLine($"[Startup] WebsiteRoot={(websiteRoot ?? "NOT FOUND")}");

Console.WriteLine($"[Startup] WebRoot={app.Environment.WebRootPath ?? "(default)"}");

var uploadsTeachersDir = UploadPaths.GetTeachersUploadDirectory(app.Environment);
Console.WriteLine($"[Startup] UploadsTeachersDir={uploadsTeachersDir}");

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsTeachersDir),
    RequestPath = "/uploads/teachers",
    OnPrepareResponse = ctx => ctx.Context.Response.Headers.CacheControl = "public,max-age=604800"
});

if (adminRoot is not null)
{
    var adminFiles = new PhysicalFileProvider(adminRoot);
    app.MapGet("/admin", () => Results.Redirect("/admin/"));
    app.Map("/admin", adminApp =>
    {
        adminApp.UseDefaultFiles(new DefaultFilesOptions { FileProvider = adminFiles });
        adminApp.UseStaticFiles(new StaticFileOptions { FileProvider = adminFiles });
        adminApp.Run(async ctx =>
        {
            ctx.Response.ContentType = "text/html; charset=utf-8";
            await ctx.Response.SendFileAsync(Path.Combine(adminRoot, "index.html"));
        });
    });
}

if (websiteRoot is not null)
{
    var websiteFiles = new PhysicalFileProvider(websiteRoot);
    app.UseWhen(ctx => !ctx.Request.Path.StartsWithSegments("/admin")
        && !ctx.Request.Path.StartsWithSegments("/api")
        && !ctx.Request.Path.StartsWithSegments("/uploads"), branch =>
    {
        branch.UseDefaultFiles(new DefaultFilesOptions { FileProvider = websiteFiles });
        branch.UseStaticFiles(new StaticFileOptions { FileProvider = websiteFiles });
    });
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

var connectionString = app.Configuration.GetConnectionString("DefaultConnection") ?? "";
var dbProvider = DatabaseProviderExtensions.IsSqlServerConnection(connectionString) ? "sqlserver" : "sqlite";

app.MapGet("/health", async (ApplicationDbContext db) =>
{
    var canConnect = false;
    if (dbReady)
    {
        try { canConnect = await db.Database.CanConnectAsync(); } catch { /* ignore */ }
    }

    var uploadsOk = UploadPaths.TryEnsureWritableDirectory(uploadsTeachersDir, out _);

    return Results.Ok(new
    {
        ok = dbReady && canConnect,
        status = dbReady && canConnect ? "healthy" : "degraded",
        environment = app.Environment.EnvironmentName,
        database = dbProvider,
        databaseReady = dbReady && canConnect,
        databaseError = dbError,
        uploadsReady = uploadsOk,
        uploadsPath = uploadsTeachersDir,
        admin = adminRoot is not null,
        website = websiteRoot is not null,
        timestamp = DateTime.UtcNow
    });
});

app.Run();

static async Task RunDatabaseBootstrapAsync(string[] args)
{
    var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = args });
    builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
    var app = builder.Build();
    var (ok, error) = await InitializeDatabaseAsync(app);
    if (!ok)
    {
        Console.Error.WriteLine($"[Bootstrap] Failed: {error}");
        Environment.Exit(1);
    }

    Console.WriteLine("[Bootstrap] Database created successfully.");
}

static async Task<(bool ok, string? error)> InitializeDatabaseAsync(WebApplication app)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var finance = scope.ServiceProvider.GetRequiredService<IFinanceService>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var resetDb = config.GetValue("Seed:ResetDatabase", false);

        Console.WriteLine("[Startup] Running database migrations...");
        await db.Database.MigrateAsync();
        await DbSeeder.SeedAsync(db, finance, resetDb);
        var canConnect = await db.Database.CanConnectAsync();
        Console.WriteLine($"[Startup] Database ready ({canConnect}).");
        return (canConnect, null);
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"[Startup] Database initialization failed: {ex}");
        return (false, ex.Message);
    }
}

static void RestoreSeedDatabaseIfNeeded(string connectionString)
{
    var dbPath = ExtractSqlitePath(connectionString);
    var seedPath = Path.Combine(AppContext.BaseDirectory, "seed", "educationcenter.db");
    if (dbPath is null || !File.Exists(seedPath))
        return;

    try
    {
        var directory = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        if (!File.Exists(dbPath) || new FileInfo(dbPath).Length < 1024)
        {
            File.Copy(seedPath, dbPath, overwrite: true);
            Console.WriteLine($"[Startup] Restored seed database to {dbPath}");
        }
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"[Startup] Could not restore seed database: {ex.Message}");
    }
}

static string? ExtractSqlitePath(string connectionString)
{
    foreach (var part in connectionString.Split(';'))
    {
        var trimmed = part.Trim();
        if (trimmed.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
            return trimmed["Data Source=".Length..].Trim();
    }

    return null;
}

static string? EnsureDatabaseConnectionString()
{
    var existing = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
    if (!string.IsNullOrWhiteSpace(existing))
    {
        var trimmed = existing.Trim();
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", trimmed);
        Console.WriteLine("[Startup] Database connection configured via environment.");
        return trimmed;
    }

    var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
    var isProduction = string.Equals(environment, "Production", StringComparison.OrdinalIgnoreCase);
    var isContainer = File.Exists("/.dockerenv") || Directory.Exists("/app");

    if (!isProduction && !isContainer)
        return null;

    foreach (var dir in new[] { "/data", "/app" })
    {
        try
        {
            Directory.CreateDirectory(dir);
            var probe = Path.Combine(dir, ".write-test");
            File.WriteAllText(probe, "1");
            File.Delete(probe);
            var conn = $"Data Source={Path.Combine(dir, "educationcenter.db")}";
            Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", conn);
            Console.WriteLine($"[Startup] Database connection: {conn}");
            return conn;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Startup] DB path not writable: {dir} ({ex.Message})");
        }
    }

    var fallback = "Data Source=/app/educationcenter.db";
    Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", fallback);
    Console.WriteLine($"[Startup] Database connection fallback: {fallback}");
    return fallback;
}

static void EnsureDataDirectories()
{
    foreach (var dir in new[] { "/data", "/data/wwwroot", "/data/wwwroot/uploads/teachers" })
    {
        try
        {
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[Startup] Could not create directory {dir}: {ex.Message}");
        }
    }
}

static string? ResolvePath(string envKey, IWebHostEnvironment env, string folderName)
{
    var candidates = new[]
    {
        Environment.GetEnvironmentVariable(envKey),
        Path.Combine(env.ContentRootPath, folderName),
        Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "..", "..", folderName)),
        Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", folderName))
    };

    foreach (var candidate in candidates)
    {
        if (string.IsNullOrWhiteSpace(candidate)) continue;
        var fullPath = Path.GetFullPath(candidate);
        if (Directory.Exists(fullPath)) return fullPath;
    }

    return null;
}
