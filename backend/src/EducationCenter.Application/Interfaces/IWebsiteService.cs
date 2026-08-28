using EducationCenter.Application.DTOs.Website;

namespace EducationCenter.Application.Interfaces;

public interface IWebsiteService
{
    Task<PublicSiteDto> GetPublicSiteAsync(string lang, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WebsiteTeacherAdminDto>> GetTeachersForAdminAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WebsiteCourseAdminDto>> GetCoursesForAdminAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WebsiteCenterAdminDto>> GetCentersForAdminAsync(CancellationToken cancellationToken = default);
    Task<WebsiteTeacherAdminDto> UpdateTeacherAsync(Guid id, UpdateWebsiteTeacherDto dto, CancellationToken cancellationToken = default);
    Task<WebsiteTeacherAdminDto> SetTeacherVisibilityAsync(Guid id, SetWebsiteVisibilityDto dto, CancellationToken cancellationToken = default);
    Task<WebsiteCourseAdminDto> SetCourseVisibilityAsync(Guid id, SetWebsiteVisibilityDto dto, CancellationToken cancellationToken = default);
    Task<WebsiteCenterAdminDto> SetCenterVisibilityAsync(Guid id, SetWebsiteVisibilityDto dto, CancellationToken cancellationToken = default);
    Task<WebsiteCourseAdminDto> UpdateCourseAsync(Guid id, UpdateWebsiteCourseDto dto, CancellationToken cancellationToken = default);
    Task<WebsiteCenterAdminDto> UpdateCenterAsync(Guid id, UpdateWebsiteCenterDto dto, CancellationToken cancellationToken = default);
    Task<string> SavePhotoAsync(Stream stream, string fileName, string? contentType = null, CancellationToken cancellationToken = default);
    Task<WebsiteSettingsDto> GetSettingsAsync(CancellationToken cancellationToken = default);
    Task<WebsiteSettingsDto> UpdateSettingsAsync(UpdateWebsiteSettingsDto dto, CancellationToken cancellationToken = default);
}
