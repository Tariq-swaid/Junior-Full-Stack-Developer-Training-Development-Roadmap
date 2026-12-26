using Clinic.Api.Extensions;
using Clinic.Application.Admin;
using Clinic.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Controllers;

/// <summary>Admin: doctor leave and clinic closures.</summary>
[ApiController]
[Route("api/admin/time-off")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class AdminTimeOffController(ITimeOffService timeOff) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] bool includePast, CancellationToken ct) =>
        Ok(await timeOff.ListAsync(includePast, ct));

    /// <summary>
    /// doctorId = null closes the whole clinic. Times are local clinic time without a time zone
    /// (2027-01-05T00:00:00). The response includes how many existing appointments were hit.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTimeOffRequest request, CancellationToken ct)
    {
        var actor = User.ToStaffActor();
        if (actor is null) return Unauthorized();

        if (request.StartDateTime.Kind != DateTimeKind.Unspecified || request.EndDateTime.Kind != DateTimeKind.Unspecified)
            return ApiErrors.InvalidDateTime.ToProblem();

        var result = await timeOff.CreateAsync(request, actor.UserId, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await timeOff.DeleteAsync(id, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return NoContent();
    }
}