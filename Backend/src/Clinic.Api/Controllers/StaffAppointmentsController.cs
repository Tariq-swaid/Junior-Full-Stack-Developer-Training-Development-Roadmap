using Clinic.Api.Contracts;
using Clinic.Api.Extensions;
using Clinic.Application.Abstractions;
using Clinic.Application.Appointments;
using Clinic.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Controllers;

[ApiController]
[Route("api/staff")]
[Authorize]
public sealed class StaffAppointmentsController(
    IStaffAppointmentQueries queries,
    IAppointmentService appointments,
    IClock clock) : ControllerBase
{
    /// <summary>Day list (default today). A doctor automatically sees only their own appointments.</summary>
    [HttpGet("appointments")]
    public async Task<IActionResult> GetDay([FromQuery] DateOnly? date, [FromQuery] int? doctorId, CancellationToken ct)
    {
        var actor = User.ToStaffActor();
        if (actor is null) return Unauthorized();

        var result = await queries.GetDayAsync(actor, date ?? clock.Today, doctorId, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    [HttpGet("appointments/search")]
    [Authorize(Roles = RoleNames.AdminOrReceptionist)]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken ct)
    {
        var actor = User.ToStaffActor();
        if (actor is null) return Unauthorized();

        var result = await queries.SearchAsync(actor, q, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    /// <summary>Appointments hit by a leave or closure: call these patients and rebook.</summary>
    [HttpGet("appointments/needs-reschedule")]
    [Authorize(Roles = RoleNames.AdminOrReceptionist)]
    public async Task<IActionResult> NeedsReschedule(CancellationToken ct)
    {
        var actor = User.ToStaffActor();
        if (actor is null) return Unauthorized();

        var result = await queries.GetNeedsRescheduleAsync(actor, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    /// <summary>Book for a patient who phoned or walked in. Starts Confirmed, no minimum lead time.</summary>
    [HttpPost("appointments")]
    [Authorize(Roles = RoleNames.AdminOrReceptionist)]
    public async Task<IActionResult> Book([FromBody] BookingRequest request, CancellationToken ct)
    {
        var actor = User.ToStaffActor();
        if (actor is null) return Unauthorized();

        if (request.StartDateTime.Kind != DateTimeKind.Unspecified)
            return ApiErrors.InvalidDateTime.ToProblem();

        var result = await appointments.BookAsync(
            new BookAppointmentRequest(
                request.DoctorId, request.ServiceId, request.StartDateTime,
                request.PatientName, request.Phone, request.Note),
            staffUserId: actor.UserId, ct);

        if (result.IsFailure) return result.Error.ToProblem();
        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    /// <summary>Confirm, check in, cancel, mark no-show or complete.</summary>
    [HttpPost("appointments/{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeStatusRequest request, CancellationToken ct)
    {
        var actor = User.ToStaffActor();
        if (actor is null) return Unauthorized();

        var result = await appointments.ChangeStatusAsync(id, request.Status, actor, request.Note, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    /// <summary>Earlier completed visits of a patient, with the doctor's notes.</summary>
    [HttpGet("patients/{patientId:int}/visits")]
    [Authorize(Roles = RoleNames.AdminOrDoctor)]
    public async Task<IActionResult> PatientVisits(int patientId, CancellationToken ct)
    {
        var actor = User.ToStaffActor();
        if (actor is null) return Unauthorized();

        var result = await queries.GetPatientVisitsAsync(actor, patientId, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }
}