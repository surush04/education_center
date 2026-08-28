namespace EducationCenter.Application.DTOs.Website;

public record LocalizedFieldDto(string Tg, string Ru, string En);

public record PublicTeacherDto(
    Guid Id,
    string FullName,
    string? Role,
    string? Bio,
    string? Experience,
    string? PhotoUrl,
    string? CenterName);

public record PublicCourseDto(
    Guid Id,
    string Name,
    string? Description,
    string? Duration,
    string? Schedule);

public record PublicCenterDto(
    Guid Id,
    string Name,
    string? Address,
    string? Phone,
    string? Email,
    string? Description,
    string? WorkingHours,
    string? MapUrl,
    int StudentCount,
    int TeacherCount,
    int CourseCount);

public record PublicSiteStatsDto(
    int StudentCount,
    int TeacherCount,
    int CourseCount,
    int? SatisfactionPercent);

public record PublicSiteDto(
    IReadOnlyList<PublicCenterDto> Centers,
    IReadOnlyList<PublicCourseDto> Courses,
    IReadOnlyList<PublicTeacherDto> Teachers,
    PublicSiteStatsDto Stats);

public record WebsiteSettingsDto(int? SatisfactionPercent);

public record UpdateWebsiteSettingsDto(int? SatisfactionPercent);

public record WebsiteTeacherAdminDto(
    Guid Id,
    string FullName,
    string? CenterName,
    string? Subject,
    LocalizedFieldDto? Bio,
    LocalizedFieldDto? Experience,
    string? PhotoUrl,
    bool IsActive,
    bool ShowOnWebsite,
    int WebsiteDisplayOrder);

public record SetWebsiteVisibilityDto(bool ShowOnWebsite);

public record WebsiteCourseAdminDto(
    Guid Id,
    string Name,
    LocalizedFieldDto? Description,
    LocalizedFieldDto? Duration,
    LocalizedFieldDto? Schedule,
    bool ShowOnWebsite,
    int WebsiteDisplayOrder);

public record WebsiteCenterAdminDto(
    Guid Id,
    string Name,
    string? Address,
    string? Phone,
    string? Email,
    LocalizedFieldDto? Description,
    string? WorkingHours,
    string? MapUrl,
    bool ShowOnWebsite,
    int WebsiteDisplayOrder);

public record UpdateWebsiteTeacherDto(
    LocalizedFieldDto? Bio,
    LocalizedFieldDto? Experience,
    string? PhotoUrl,
    bool ShowOnWebsite,
    int WebsiteDisplayOrder,
    string? Subject);

public record UpdateWebsiteCourseDto(
    LocalizedFieldDto? Description,
    LocalizedFieldDto? Duration,
    LocalizedFieldDto? Schedule,
    bool ShowOnWebsite,
    int WebsiteDisplayOrder);

public record UpdateWebsiteCenterDto(
    LocalizedFieldDto? Description,
    string? WorkingHours,
    string? MapUrl,
    bool ShowOnWebsite,
    int WebsiteDisplayOrder,
    string? Address,
    string? Phone,
    string? Email);
