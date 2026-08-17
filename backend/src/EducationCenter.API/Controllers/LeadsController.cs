using EducationCenter.Application.DTOs.Leads;
using EducationCenter.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeadsController(ILeadService leadService) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] CreateLeadDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await leadService.CreateAsync(dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    [Authorize(Roles = "CenterAdmin,Owner")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await leadService.GetAllAsync(cancellationToken));

    [HttpGet("new-count")]
    [Authorize(Roles = "CenterAdmin,Owner")]
    public async Task<IActionResult> GetNewCount(CancellationToken cancellationToken)
        => Ok(new { count = await leadService.GetNewCountAsync(cancellationToken) });

    [HttpPost("{id:guid}/reply")]
    [Authorize(Roles = "CenterAdmin,Owner")]
    public async Task<IActionResult> Reply(Guid id, [FromBody] ReplyLeadDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await leadService.ReplyAsync(id, dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
