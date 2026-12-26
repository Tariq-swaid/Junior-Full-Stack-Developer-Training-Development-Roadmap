using Clinic.Api.Contracts;
using Clinic.Api.Extensions;
using Clinic.Application.Admin;
using Clinic.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Controllers;

/// <summary>Admin: services, doctors and their weekly hours.</summary>
[ApiController]
[Route("api/admin")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class AdminCatalogController(ICatalogAdminService catalog) : ControllerBase
{
    // ---------------------------------------------------------------- services

    [HttpGet("services")]
    public async Task<IActionResult> GetServices(CancellationToken ct) => Ok(await catalog.GetServicesAsync(ct));

    [HttpPost("services")]
    public async Task<IActionResult> CreateService([FromBody] SaveServiceRequest request, CancellationToken ct)
    {
        var result = await catalog.CreateServiceAsync(request, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("services/{id:int}")]
    public async Task<IActionResult> UpdateService(int id, [FromBody] SaveServiceRequest request, CancellationToken ct)
    {
        var result = await catalog.UpdateServiceAsync(id, request, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    [HttpPost("services/{id:int}/active")]
    public async Task<IActionResult> SetServiceActive(int id, [FromBody] SetActiveRequest request, CancellationToken ct)
    {
        var result = await catalog.SetServiceActiveAsync(id, request.IsActive, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    // ---------------------------------------------------------------- doctors

    [HttpGet("doctors")]
    public async Task<IActionResult> GetDoctors(CancellationToken ct) => Ok(await catalog.GetDoctorsAsync(ct));

    [HttpPost("doctors")]
    public async Task<IActionResult> CreateDoctor([FromBody] CreateDoctorRequest request, CancellationToken ct)
    {
        var result = await catalog.CreateDoctorAsync(request, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("doctors/{id:int}")]
    public async Task<IActionResult> UpdateDoctor(int id, [FromBody] UpdateDoctorRequest request, CancellationToken ct)
    {
        var result = await catalog.UpdateDoctorAsync(id, request, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    /// <summary>Disabling a doctor also blocks their login and flags their upcoming appointments for rescheduling.</summary>
    [HttpPost("doctors/{id:int}/active")]
    public async Task<IActionResult> SetDoctorActive(int id, [FromBody] SetActiveRequest request, CancellationToken ct)
    {
        var result = await catalog.SetDoctorActiveAsync(id, request.IsActive, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    [HttpPut("doctors/{id:int}/services")]
    public async Task<IActionResult> SetDoctorServices(int id, [FromBody] SetServicesRequest request, CancellationToken ct)
    {
        var result = await catalog.SetDoctorServicesAsync(id, request.ServiceIds, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    // ---------------------------------------------------------------- weekly hours

    [HttpGet("doctors/{id:int}/schedule")]
    public async Task<IActionResult> GetSchedule(int id, CancellationToken ct)
    {
        var result = await catalog.GetScheduleAsync(id, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    /// <summary>Replaces the whole week. The response says how many existing appointments no longer fit.</summary>
    [HttpPut("doctors/{id:int}/schedule")]
    public async Task<IActionResult> SaveSchedule(int id, [FromBody] SaveScheduleRequest request, CancellationToken ct)
    {
        var result = await catalog.SaveScheduleAsync(id, request.Days, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }
}