using Microsoft.AspNetCore.Hosting;

namespace EducationCenter.Infrastructure.Services;

public static class UploadPaths
{
    public static string GetTeachersUploadDirectory(IWebHostEnvironment env)
    {
        var candidates = new List<string>();

        if (!string.IsNullOrWhiteSpace(env.WebRootPath))
            candidates.Add(Path.Combine(env.WebRootPath, "uploads", "teachers"));

        candidates.Add("/data/wwwroot/uploads/teachers");
        candidates.Add(Path.Combine(env.ContentRootPath, "wwwroot", "uploads", "teachers"));
        candidates.Add(Path.Combine(AppContext.BaseDirectory, "wwwroot", "uploads", "teachers"));

        foreach (var dir in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (TryEnsureWritableDirectory(dir, out var resolved))
                return resolved;
        }

        var fallback = Path.Combine(env.ContentRootPath, "wwwroot", "uploads", "teachers");
        Directory.CreateDirectory(fallback);
        return fallback;
    }

    public static bool TryEnsureWritableDirectory(string directory, out string resolved)
    {
        resolved = Path.GetFullPath(directory);
        try
        {
            Directory.CreateDirectory(resolved);
            var probe = Path.Combine(resolved, ".write-test");
            File.WriteAllText(probe, "ok");
            File.Delete(probe);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static string? NormalizePhotoUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return url;

        if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return uri.AbsolutePath;
            return url;
        }

        return url.StartsWith('/') ? url : $"/{url}";
    }

    public static string ResolvePhotoExtension(string fileName, string? contentType)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (ext is ".jpg" or ".jpeg" or ".png" or ".webp")
            return ext == ".jpeg" ? ".jpg" : ext;

        return contentType?.ToLowerInvariant() switch
        {
            "image/jpeg" or "image/jpg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            _ => ".jpg"
        };
    }
}
