using Clinic.Api.Contracts;
using Clinic.Api.Extensions;
using Clinic.Application.Admin;
using Clinic.Application.Settings;
using Clinic.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Controllers;

/// <summary>Admin: staff accounts and clinic settings.</summary>
[ApiController]
[Route("api/admin")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class AdminStaffController(IStaffAdminService staff, ISettingsService settings) : ControllerBase
{
    [HttpGet("staff")]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await staff.ListAsync(ct));

    [HttpPost("staff")]
    public async Task<IActionResult> Create([FromBody] CreateStaffRequest request, CancellationToken ct)
    {
        var result = await staff.CreateAsync(request, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPost("staff/{id:int}/active")]
    public async Task<IActionResult> SetActive(int id, [FromBody] SetActiveRequest request, CancellationToken ct)
    {
        var actor = User.ToStaffActor();
        if (actor is null) return Unauthorized();

        var result = await staff.SetActiveAsync(id, request.IsActive, actor.UserId, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    [HttpGet("settings")]
    public async Task<IActionResult> GetSettings(CancellationToken ct) => Ok(await settings.GetAsync(ct));

    [HttpPut("settings")]
    public async Task<IActionResult> UpdateSettings([FromBody] ClinicConfig request, CancellationToken ct)
    {
        var result = await settings.UpdateAsync(request, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }
}