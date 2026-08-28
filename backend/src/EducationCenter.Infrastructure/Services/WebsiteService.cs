using System.Text.Json;
using EducationCenter.Application.DTOs.Website;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Common;
using EducationCenter.Domain.Enums;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Services;

public class WebsiteService(
    ApplicationDbContext db,
    ICurrentUserService currentUser,
    IWebHostEnvironment env) : IWebsiteService
{
    public async Task<PublicSiteDto> GetPublicSiteAsync(string lang, CancellationToken cancellationToken = default)
    {
        var language = NormalizeLang(lang);

        var activeCenterIds = await db.LearningCenters
            .Where(c => c.IsActive)
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);

        var centers = await db.LearningCenters
            .Where(c => c.IsActive && c.ShowOnWebsite)
            .OrderBy(c => c.WebsiteDisplayOrder).ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        var centerStats = await BuildCenterStatsAsync(activeCenterIds, cancellationToken);

        var allWebsiteCourses = await db.Courses
            .Where(c => !c.IsArchived && c.ShowOnWebsite && activeCenterIds.Contains(c.CenterId))
            .OrderBy(c => c.WebsiteDisplayOrder).ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        var uniqueCourses = allWebsiteCourses
            .GroupBy(c => c.Name.Trim().ToLowerInvariant())
            .Select(g => g.First())
            .ToList();

        var teachers = await db.Teachers
            .Include(t => t.Center)
            .Where(t => t.IsActive && t.ShowOnWebsite && activeCenterIds.Contains(t.CenterId))
            .OrderBy(t => t.WebsiteDisplayOrder).ThenBy(t => t.LastName)
            .ToListAsync(cancellationToken);

        var studentCount = await db.Students
            .CountAsync(s => s.IsActive && activeCenterIds.Contains(s.CenterId), cancellationToken);

        var teacherCount = await db.Teachers
            .CountAsync(t => t.IsActive && activeCenterIds.Contains(t.CenterId), cancellationToken);

        var settings = await db.WebsiteSettings.FirstOrDefaultAsync(cancellationToken)
            ?? new Domain.Entities.WebsiteSettings();

        var stats = new PublicSiteStatsDto(
            studentCount,
            teacherCount,
            uniqueCourses.Count,
            settings.SatisfactionPercent);

        return new PublicSiteDto(
            centers.Select(c => MapPublicCenter(c, language,
                centerStats.TryGetValue(c.Id, out var st) ? st : (0, 0, 0))).ToList(),
            uniqueCourses.Select(c => MapPublicCourse(c, language)).ToList(),
            teachers.Select(t => MapPublicTeacher(t, language)).ToList(),
            stats);
    }

    public async Task<WebsiteSettingsDto> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        var settings = await EnsureSettingsAsync(cancellationToken);
        return new WebsiteSettingsDto(settings.SatisfactionPercent);
    }

    public async Task<WebsiteSettingsDto> UpdateSettingsAsync(UpdateWebsiteSettingsDto dto, CancellationToken cancellationToken = default)
    {
        var settings = await EnsureSettingsAsync(cancellationToken);
        settings.SatisfactionPercent = dto.SatisfactionPercent is >= 0 and <= 100 ? dto.SatisfactionPercent : null;
        settings.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return new WebsiteSettingsDto(settings.SatisfactionPercent);
    }

    private async Task<Domain.Entities.WebsiteSettings> EnsureSettingsAsync(CancellationToken cancellationToken)
    {
        var settings = await db.WebsiteSettings.FirstOrDefaultAsync(cancellationToken);
        if (settings is not null) return settings;
        settings = new Domain.Entities.WebsiteSettings();
        db.WebsiteSettings.Add(settings);
        await db.SaveChangesAsync(cancellationToken);
        return settings;
    }

    private async Task<Dictionary<Guid, (int Students, int Teachers, int Courses)>> BuildCenterStatsAsync(
        List<Guid> centerIds, CancellationToken cancellationToken)
    {
        var students = await db.Students
            .Where(s => s.IsActive && centerIds.Contains(s.CenterId))
            .GroupBy(s => s.CenterId)
            .Select(g => new { CenterId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var teachers = await db.Teachers
            .Where(t => t.IsActive && centerIds.Contains(t.CenterId))
            .GroupBy(t => t.CenterId)
            .Select(g => new { CenterId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var courses = await db.Courses
            .Where(c => !c.IsArchived && c.ShowOnWebsite && centerIds.Contains(c.CenterId))
            .ToListAsync(cancellationToken);

        var courseCounts = courses
            .GroupBy(c => c.CenterId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(c => c.Name.Trim().ToLowerInvariant()).Distinct().Count());

        var result = new Dictionary<Guid, (int, int, int)>();
        foreach (var id in centerIds)
        {
            var sc = students.FirstOrDefault(x => x.CenterId == id)?.Count ?? 0;
            var tc = teachers.FirstOrDefault(x => x.CenterId == id)?.Count ?? 0;
            var cc = courseCounts.GetValueOrDefault(id);
            result[id] = (sc, tc, cc);
        }
        return result;
    }

    public async Task<IReadOnlyList<WebsiteTeacherAdminDto>> GetTeachersForAdminAsync(CancellationToken cancellationToken = default)
    {
        var query = ScopeTeachers(db.Teachers.Include(t => t.Center));
        var teachers = await query.OrderBy(t => t.WebsiteDisplayOrder).ThenBy(t => t.LastName).ToListAsync(cancellationToken);
        return teachers.Select(MapTeacherAdmin).ToList();
    }

    public async Task<IReadOnlyList<WebsiteCourseAdminDto>> GetCoursesForAdminAsync(CancellationToken cancellationToken = default)
    {
        var query = ScopeCourses(db.Courses);
        var courses = await query.OrderBy(c => c.WebsiteDisplayOrder).ThenBy(c => c.Name).ToListAsync(cancellationToken);
        return courses.Select(MapCourseAdmin).ToList();
    }

    public async Task<IReadOnlyList<WebsiteCenterAdminDto>> GetCentersForAdminAsync(CancellationToken cancellationToken = default)
    {
        var query = ScopeCenters(db.LearningCenters);
        var centers = await query.OrderBy(c => c.WebsiteDisplayOrder).ThenBy(c => c.Name).ToListAsync(cancellationToken);
        return centers.Select(MapCenterAdmin).ToList();
    }

    public async Task<WebsiteTeacherAdminDto> UpdateTeacherAsync(Guid id, UpdateWebsiteTeacherDto dto, CancellationToken cancellationToken = default)
    {
        var teacher = await ScopeTeachers(db.Teachers).FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Teacher not found.");

        if (dto.Bio is not null) teacher.BioJson = ToJson(dto.Bio);
        if (dto.Experience is not null) teacher.ExperienceJson = ToJson(dto.Experience);
        if (dto.PhotoUrl is not null) teacher.PhotoUrl = UploadPaths.NormalizePhotoUrl(dto.PhotoUrl);
        if (dto.Subject is not null) teacher.Subject = dto.Subject;
        teacher.ShowOnWebsite = dto.ShowOnWebsite;
        teacher.WebsiteDisplayOrder = dto.WebsiteDisplayOrder;
        teacher.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return MapTeacherAdmin(teacher);
    }

    public async Task<WebsiteTeacherAdminDto> SetTeacherVisibilityAsync(Guid id, SetWebsiteVisibilityDto dto, CancellationToken cancellationToken = default)
    {
        var teacher = await ScopeTeachers(db.Teachers.Include(t => t.Center)).FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Teacher not found.");
        teacher.ShowOnWebsite = dto.ShowOnWebsite;
        teacher.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return MapTeacherAdmin(teacher);
    }

    public async Task<WebsiteCourseAdminDto> SetCourseVisibilityAsync(Guid id, SetWebsiteVisibilityDto dto, CancellationToken cancellationToken = default)
    {
        var course = await ScopeCourses(db.Courses).FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Course not found.");
        course.ShowOnWebsite = dto.ShowOnWebsite;
        course.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return MapCourseAdmin(course);
    }

    public async Task<WebsiteCenterAdminDto> SetCenterVisibilityAsync(Guid id, SetWebsiteVisibilityDto dto, CancellationToken cancellationToken = default)
    {
        var center = await ScopeCenters(db.LearningCenters).FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Center not found.");
        center.ShowOnWebsite = dto.ShowOnWebsite;
        center.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return MapCenterAdmin(center);
    }

    public async Task<WebsiteCourseAdminDto> UpdateCourseAsync(Guid id, UpdateWebsiteCourseDto dto, CancellationToken cancellationToken = default)
    {
        var course = await ScopeCourses(db.Courses).FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Course not found.");

        if (dto.Description is not null) course.PublicDescriptionJson = ToJson(dto.Description);
        if (dto.Duration is not null) course.WebsiteDurationJson = ToJson(dto.Duration);
        if (dto.Schedule is not null) course.WebsiteScheduleJson = ToJson(dto.Schedule);
        course.ShowOnWebsite = dto.ShowOnWebsite;
        course.WebsiteDisplayOrder = dto.WebsiteDisplayOrder;
        course.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return MapCourseAdmin(course);
    }

    public async Task<WebsiteCenterAdminDto> UpdateCenterAsync(Guid id, UpdateWebsiteCenterDto dto, CancellationToken cancellationToken = default)
    {
        var center = await ScopeCenters(db.LearningCenters).FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Center not found.");

        if (dto.Description is not null) center.DescriptionJson = ToJson(dto.Description);
        if (dto.WorkingHours is not null) center.WorkingHours = dto.WorkingHours;
        if (dto.MapUrl is not null) center.MapUrl = dto.MapUrl;
        if (dto.Address is not null) center.Address = dto.Address;
        if (dto.Phone is not null) center.Phone = dto.Phone;
        if (dto.Email is not null) center.Email = dto.Email;
        center.ShowOnWebsite = dto.ShowOnWebsite;
        center.WebsiteDisplayOrder = dto.WebsiteDisplayOrder;
        center.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return MapCenterAdmin(center);
    }

    public async Task<string> SavePhotoAsync(Stream stream, string fileName, string? contentType = null, CancellationToken cancellationToken = default)
    {
        var ext = UploadPaths.ResolvePhotoExtension(fileName, contentType);
        if (ext is not (".jpg" or ".png" or ".webp"))
            throw new InvalidOperationException("Only JPG, PNG, WEBP images are allowed.");

        var uploadsDir = UploadPaths.GetTeachersUploadDirectory(env);
        var safeName = $"{Guid.NewGuid():N}{ext}";
        var path = Path.Combine(uploadsDir, safeName);

        await using (var file = File.Create(path))
        {
            await stream.CopyToAsync(file, cancellationToken);
        }

        if (!File.Exists(path) || new FileInfo(path).Length == 0)
            throw new InvalidOperationException("Upload failed: file was not saved.");

        return $"/uploads/teachers/{safeName}";
    }

    private IQueryable<Domain.Entities.Teacher> ScopeTeachers(IQueryable<Domain.Entities.Teacher> query)
    {
        if (currentUser.Role == UserRole.Owner) return query;
        var centerId = CenterScope.RequireScopedCenterId(currentUser);
        return query.Where(t => t.CenterId == centerId);
    }

    private IQueryable<Domain.Entities.Course> ScopeCourses(IQueryable<Domain.Entities.Course> query)
    {
        if (currentUser.Role == UserRole.Owner) return query;
        var centerId = CenterScope.RequireScopedCenterId(currentUser);
        return query.Where(c => c.CenterId == centerId);
    }

    private IQueryable<Domain.Entities.LearningCenter> ScopeCenters(IQueryable<Domain.Entities.LearningCenter> query)
    {
        if (currentUser.Role == UserRole.Owner) return query.Where(c => c.IsActive);
        var centerId = CenterScope.RequireScopedCenterId(currentUser);
        return query.Where(c => c.Id == centerId);
    }

    private static string NormalizeLang(string lang) =>
        lang?.ToLowerInvariant() switch { "ru" => "ru", "en" => "en", _ => "tg" };

    private static PublicTeacherDto MapPublicTeacher(Domain.Entities.Teacher t, string lang) => new(
        t.Id, t.FullName, t.Subject,
        LocalizedText.Pick(t.BioJson, lang),
        LocalizedText.Pick(t.ExperienceJson, lang),
        t.PhotoUrl,
        t.Center?.Name);

    private static PublicCourseDto MapPublicCourse(Domain.Entities.Course c, string lang) => new(
        c.Id, c.Name,
        LocalizedText.Pick(c.PublicDescriptionJson, lang) ?? c.Description,
        LocalizedText.Pick(c.WebsiteDurationJson, lang),
        LocalizedText.Pick(c.WebsiteScheduleJson, lang));

    private static PublicCenterDto MapPublicCenter(
        Domain.Entities.LearningCenter c, string lang, (int Students, int Teachers, int Courses) counts) => new(
        c.Id, c.Name, c.Address, c.Phone, c.Email,
        LocalizedText.Pick(c.DescriptionJson, lang),
        c.WorkingHours, c.MapUrl,
        counts.Students, counts.Teachers, counts.Courses);

    private static WebsiteTeacherAdminDto MapTeacherAdmin(Domain.Entities.Teacher t) => new(
        t.Id, t.FullName, t.Center?.Name, t.Subject,
        ParseField(t.BioJson), ParseField(t.ExperienceJson),
        t.PhotoUrl, t.IsActive, t.ShowOnWebsite, t.WebsiteDisplayOrder);

    private static WebsiteCourseAdminDto MapCourseAdmin(Domain.Entities.Course c) => new(
        c.Id, c.Name,
        ParseField(c.PublicDescriptionJson),
        ParseField(c.WebsiteDurationJson),
        ParseField(c.WebsiteScheduleJson),
        c.ShowOnWebsite, c.WebsiteDisplayOrder);

    private static WebsiteCenterAdminDto MapCenterAdmin(Domain.Entities.LearningCenter c) => new(
        c.Id, c.Name, c.Address, c.Phone, c.Email,
        ParseField(c.DescriptionJson),
        c.WorkingHours, c.MapUrl,
        c.ShowOnWebsite, c.WebsiteDisplayOrder);

    private static LocalizedFieldDto? ParseField(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            var map = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            if (map is null) return null;
            map.TryGetValue("tg", out var tg);
            map.TryGetValue("ru", out var ru);
            map.TryGetValue("en", out var en);
            return new LocalizedFieldDto(tg ?? "", ru ?? "", en ?? "");
        }
        catch { return null; }
    }

    private static string ToJson(LocalizedFieldDto field) =>
        LocalizedText.Create(field.Tg, field.Ru, field.En);
}
