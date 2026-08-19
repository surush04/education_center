using System.Text.Json.Serialization;
using EducationCenter.Infrastructure;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.Extensions.FileProviders;

EnsureDataDirectories();

var webRootPath = Environment.GetEnvironmentVariable("WEBROOT_PATH");
if (!string.IsNullOrWhiteSpace(webRootPath))
    Directory.CreateDirectory(Path.Combine(webRootPath, "uploads", "teachers"));

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = string.IsNullOrWhiteSpace(webRootPath) ? null : webRootPath
});

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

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
