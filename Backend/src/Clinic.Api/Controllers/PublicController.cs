using Clinic.Api.Contracts;
using Clinic.Api.Extensions;
using Clinic.Application.Appointments;
using Clinic.Application.Availability;
using Clinic.Application.Catalog;
using Clinic.Application.Settings;
using Clinic.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Clinic.Api.Controllers;

/// <summary>Everything the public booking page needs. No login: the patient is identified by the private token.</summary>
[ApiController]
[Route("api/public")]
[EnableRateLimiting(ApiServiceExtensions.ReadPolicy)]
public sealed class PublicController(
    ICatalogService catalog,
    IAvailabilityService availability,
    IAppointmentService appointments,
    ISettingsService settings) : ControllerBase
{
    [HttpGet("services")]
    public async Task<ActionResult<IReadOnlyList<ServiceDto>>> GetServices(CancellationToken ct) =>
        Ok(await catalog.GetServicesAsync(ct));

    [HttpGet("doctors")]
    public async Task<ActionResult<IReadOnlyList<DoctorDto>>> GetDoctors([FromQuery] int? serviceId, CancellationToken ct) =>
        Ok(await catalog.GetDoctorsAsync(serviceId, ct));

    /// <summary>Status of every day of a month, for the calendar (greyed-out days carry the reason).</summary>
    [HttpGet("availability/calendar")]
    public async Task<ActionResult<IReadOnlyList<CalendarDay>>> GetCalendar(
        [FromQuery] int doctorId, [FromQuery] int serviceId, [FromQuery] int year, [FromQuery] int month, CancellationToken ct)
    {
        var result = await availability.GetCalendarAsync(doctorId, serviceId, year, month, forReception: false, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    /// <summary>Free start times for one day.</summary>
    [HttpGet("availability/slots")]
    public async Task<ActionResult<IReadOnlyList<TimeSlot>>> GetSlots(
        [FromQuery] int doctorId, [FromQuery] int serviceId, [FromQuery] DateOnly date, CancellationToken ct)
    {
        var result = await availability.GetSlotsAsync(doctorId, serviceId, date, forReception: false, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    [HttpPost("appointments")]
    [EnableRateLimiting(ApiServiceExtensions.BookingPolicy)]
    public async Task<ActionResult<PublicAppointmentDto>> Book([FromBody] BookingRequest request, CancellationToken ct)
    {
        // "2027-01-03T10:00:00Z" would silently shift the time; the clinic works in local time only.
        if (request.StartDateTime.Kind != DateTimeKind.Unspecified)
            return ApiErrors.InvalidDateTime.ToProblem();

        var result = await appointments.BookAsync(
            new BookAppointmentRequest(
                request.DoctorId, request.ServiceId, request.StartDateTime,
                request.PatientName, request.Phone, request.Note),
            staffUserId: null, ct);

        if (result.IsFailure) return result.Error.ToProblem();

        var dto = await ToDtoAsync(result.Value, ct);
        return CreatedAtAction(nameof(GetAppointment), new { token = dto.Token }, dto);
    }

    /// <summary>The patient's private page. The token is the only key, so keep it out of logs and analytics.</summary>
    [HttpGet("appointments/{token:guid}")]
    public async Task<ActionResult<PublicAppointmentDto>> GetAppointment(Guid token, CancellationToken ct)
    {
        var result = await appointments.GetByTokenAsync(token, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(await ToDtoAsync(result.Value, ct));
    }

    [HttpPost("appointments/{token:guid}/cancel")]
    [EnableRateLimiting(ApiServiceExtensions.BookingPolicy)]
    public async Task<ActionResult<PublicAppointmentDto>> Cancel(Guid token, CancellationToken ct)
    {
        var result = await appointments.CancelByTokenAsync(token, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(await ToDtoAsync(result.Value, ct));
    }

    private async Task<PublicAppointmentDto> ToDtoAsync(AppointmentView view, CancellationToken ct)
    {
        // The WhatsApp confirmation link only makes sense while the booking waits for confirmation.
        string? link = null;
        if (view.Status == AppointmentStatus.Pending)
        {
            var config = await settings.GetAsync(ct);
            link = WhatsAppLinkBuilder.BuildConfirmation(config.ClinicWhatsappNumber, view);
        }

        return PublicAppointmentDto.From(view, link);
    }
}