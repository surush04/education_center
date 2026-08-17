using System.Text.Json.Serialization;
using EducationCenter.Application.Interfaces;
using EducationCenter.Infrastructure;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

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

var websiteRoot = ResolveWebsiteRoot(app.Environment);
if (websiteRoot is not null)
{
    var websiteFiles = new PhysicalFileProvider(websiteRoot);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = websiteFiles });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = websiteFiles });
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

static string? ResolveWebsiteRoot(IWebHostEnvironment env)
{
    var candidates = new[]
    {
        Environment.GetEnvironmentVariable("WEBSITE_ROOT"),
        Path.Combine(env.ContentRootPath, "website"),
        Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "..", "..", "website"))
    };

    foreach (var candidate in candidates)
    {
        if (string.IsNullOrWhiteSpace(candidate)) continue;
        var fullPath = Path.GetFullPath(candidate);
        if (Directory.Exists(fullPath)) return fullPath;
    }

    return null;
}
