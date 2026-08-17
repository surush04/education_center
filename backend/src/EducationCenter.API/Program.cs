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
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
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

var websiteRoot = ResolvePath("WEBSITE_ROOT", app.Environment, "website");
if (websiteRoot is not null)
{
    var websiteFiles = new PhysicalFileProvider(websiteRoot);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = websiteFiles });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = websiteFiles });
}

var adminRoot = ResolvePath("ADMIN_ROOT", app.Environment, "admin");
if (adminRoot is not null)
{
    var adminFiles = new PhysicalFileProvider(adminRoot);
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = adminFiles,
        RequestPath = "/admin"
    });
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

if (adminRoot is not null)
{
    app.MapGet("/admin", () => Results.Redirect("/admin/"));
    app.MapWhen(
        ctx => ctx.Request.Path.StartsWithSegments("/admin") &&
               !(ctx.Request.Path.Value ?? "").Contains('.', StringComparison.Ordinal),
        adminSpa =>
        {
            adminSpa.Run(async ctx =>
            {
                ctx.Response.ContentType = "text/html; charset=utf-8";
                await ctx.Response.SendFileAsync(Path.Combine(adminRoot, "index.html"));
            });
        });
}

app.Run();

static string? ResolvePath(string envKey, IWebHostEnvironment env, string folderName)
{
    var candidates = new[]
    {
        Environment.GetEnvironmentVariable(envKey),
        Path.Combine(env.ContentRootPath, folderName),
        Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "..", "..", folderName))
    };

    foreach (var candidate in candidates)
    {
        if (string.IsNullOrWhiteSpace(candidate)) continue;
        var fullPath = Path.GetFullPath(candidate);
        if (Directory.Exists(fullPath)) return fullPath;
    }

    return null;
}
