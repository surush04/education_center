using EducationCenter.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "CenterAdmin,Owner")]
public class ScheduleController(IScheduleService scheduleService) : ControllerBase
{
    [HttpGet("calendar")]
    public async Task<IActionResult> GetCalendar(CancellationToken cancellationToken)
        => Ok(await scheduleService.GetCalendarAsync(cancellationToken));
}
