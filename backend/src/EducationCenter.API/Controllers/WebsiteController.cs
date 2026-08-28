using EducationCenter.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationCenter.API.Controllers;

[ApiController]
[Route("api/public")]
[AllowAnonymous]
public class PublicController(IWebsiteService websiteService) : ControllerBase
{
    [HttpGet("site")]
    public async Task<IActionResult> GetSite([FromQuery] string lang = "tg", CancellationToken cancellationToken = default)
        => Ok(await websiteService.GetPublicSiteAsync(lang, cancellationToken));
}

[ApiController]
[Route("api/website")]
[Authorize(Roles = "CenterAdmin,Owner")]
public class WebsiteController(IWebsiteService websiteService) : ControllerBase
{
    [HttpGet("teachers")]
    public async Task<IActionResult> GetTeachers(CancellationToken cancellationToken)
        => Ok(await websiteService.GetTeachersForAdminAsync(cancellationToken));

    [HttpGet("courses")]
    public async Task<IActionResult> GetCourses(CancellationToken cancellationToken)
        => Ok(await websiteService.GetCoursesForAdminAsync(cancellationToken));

    [HttpGet("centers")]
    public async Task<IActionResult> GetCenters(CancellationToken cancellationToken)
        => Ok(await websiteService.GetCentersForAdminAsync(cancellationToken));

    [HttpPut("teachers/{id:guid}")]
    public async Task<IActionResult> UpdateTeacher(Guid id, [FromBody] Application.DTOs.Website.UpdateWebsiteTeacherDto dto, CancellationToken cancellationToken)
    {
        try { return Ok(await websiteService.UpdateTeacherAsync(id, dto, cancellationToken)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("teachers/{id:guid}/visibility")]
    public async Task<IActionResult> SetTeacherVisibility(Guid id, [FromBody] Application.DTOs.Website.SetWebsiteVisibilityDto dto, CancellationToken cancellationToken)
    {
        try { return Ok(await websiteService.SetTeacherVisibilityAsync(id, dto, cancellationToken)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("courses/{id:guid}/visibility")]
    public async Task<IActionResult> SetCourseVisibility(Guid id, [FromBody] Application.DTOs.Website.SetWebsiteVisibilityDto dto, CancellationToken cancellationToken)
    {
        try { return Ok(await websiteService.SetCourseVisibilityAsync(id, dto, cancellationToken)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("centers/{id:guid}/visibility")]
    public async Task<IActionResult> SetCenterVisibility(Guid id, [FromBody] Application.DTOs.Website.SetWebsiteVisibilityDto dto, CancellationToken cancellationToken)
    {
        try { return Ok(await websiteService.SetCenterVisibilityAsync(id, dto, cancellationToken)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("courses/{id:guid}")]
    public async Task<IActionResult> UpdateCourse(Guid id, [FromBody] Application.DTOs.Website.UpdateWebsiteCourseDto dto, CancellationToken cancellationToken)
    {
        try { return Ok(await websiteService.UpdateCourseAsync(id, dto, cancellationToken)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("centers/{id:guid}")]
    public async Task<IActionResult> UpdateCenter(Guid id, [FromBody] Application.DTOs.Website.UpdateWebsiteCenterDto dto, CancellationToken cancellationToken)
    {
        try { return Ok(await websiteService.UpdateCenterAsync(id, dto, cancellationToken)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("upload-photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 10_000_000)]
    public async Task<IActionResult> UploadPhoto([FromForm] IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "File is required." });

        try
        {
            await using var stream = file.OpenReadStream();
            var url = await websiteService.SavePhotoAsync(stream, file.FileName, file.ContentType, cancellationToken);
            return Ok(new { url });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Upload failed.", detail = ex.Message });
        }
    }

    [HttpGet("settings")]
    [Authorize(Roles = "Owner")]
    public async Task<IActionResult> GetSettings(CancellationToken cancellationToken)
        => Ok(await websiteService.GetSettingsAsync(cancellationToken));

    [HttpPut("settings")]
    [Authorize(Roles = "Owner")]
    public async Task<IActionResult> UpdateSettings([FromBody] Application.DTOs.Website.UpdateWebsiteSettingsDto dto, CancellationToken cancellationToken)
        => Ok(await websiteService.UpdateSettingsAsync(dto, cancellationToken));
}
