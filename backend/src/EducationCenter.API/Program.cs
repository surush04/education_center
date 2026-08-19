using System.Text.Json.Serialization;
using EducationCenter.Application.Interfaces;
using EducationCenter.Infrastructure;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var webRootPath = Environment.GetEnvironmentVariable("WEBROOT_PATH");
if (!string.IsNullOrWhiteSpace(webRootPath))
{
    Directory.CreateDirectory(Path.Combine(webRootPath, "uploads", "teachers"));
    builder.WebHost.UseWebRoot(webRootPath);
}

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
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
        else
        {
            policy.SetIsOriginAllowed(_ => false);
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var finance = scope.ServiceProvider.GetRequiredService<IFinanceService>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var resetDb = config.GetValue("Seed:ResetDatabase", false);
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db, finance, resetDb);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");

var adminRoot = ResolvePath("ADMIN_ROOT", app.Environment, "admin");
var websiteRoot = ResolvePath("WEBSITE_ROOT", app.Environment, "website");

if (adminRoot is not null)
{
    var adminFiles = new PhysicalFileProvider(adminRoot);
    app.MapGet("/admin", () => Results.Redirect("/admin/"));
    app.UseWhen(ctx => ctx.Request.Path.StartsWithSegments("/admin"), branch =>
    {
        branch.UseDefaultFiles(new DefaultFilesOptions
        {
            FileProvider = adminFiles,
            RequestPath = "/admin"
        });
        branch.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = adminFiles,
            RequestPath = "/admin"
        });
        branch.Run(async ctx =>
        {
            ctx.Response.ContentType = "text/html; charset=utf-8";
            await ctx.Response.SendFileAsync(Path.Combine(adminRoot, "index.html"));
        });
    });
}

if (websiteRoot is not null)
{
    var websiteFiles = new PhysicalFileProvider(websiteRoot);
    app.UseWhen(ctx => !ctx.Request.Path.StartsWithSegments("/admin") && !ctx.Request.Path.StartsWithSegments("/api"), branch =>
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

app.MapGet("/health", () => Results.Ok(new
{
    ok = true,
    status = "healthy",
    environment = app.Environment.EnvironmentName,
    database = dbProvider,
    admin = adminRoot is not null,
    website = websiteRoot is not null,
    timestamp = DateTime.UtcNow
}));

app.Run();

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
