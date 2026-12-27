using Clinic.Application.Abstractions;
using Clinic.Application.Common;
using Clinic.Application.Settings;
using Clinic.Domain.Entities;
using Clinic.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Availability;

public sealed class AvailabilityService(IAppDbContext db, ISettingsService settings, IClock clock)
    : IAvailabilityService
{
    public async Task<Result<IReadOnlyList<TimeSlot>>> GetSlotsAsync(
        int doctorId, int serviceId, DateOnly date, bool forReception, CancellationToken cancellationToken = default)
    {
        var loaded = await LoadAsync(doctorId, serviceId, date, date, cancellationToken);
        if (loaded.IsFailure) return loaded.Error;
        var data = loaded.Value;

        var today = DateOnly.FromDateTime(data.Now);
        if (date < today || date > today.AddDays(data.Config.BookingHorizonDays))
            return Result.Success<IReadOnlyList<TimeSlot>>(Array.Empty<TimeSlot>());

        var query = AvailabilityPlanner.BuildQuery(
            date, data.DurationMinutes, data.Config, data.Now, LeadMinutes(data.Config, forReception),
            data.Schedules, data.TimeOffs, data.Appointments);

        return Result.Success<IReadOnlyList<TimeSlot>>(SlotCalculator.GetSlots(query));
    }

    public async Task<Result<IReadOnlyList<CalendarDay>>> GetCalendarAsync(
        int doctorId, int serviceId, int year, int month, bool forReception, CancellationToken cancellationToken = default)
    {
        if (month is < 1 or > 12 || year is < 2000 or > 2100)
            return Errors.Availability.InvalidMonth;

        var first = new DateOnly(year, month, 1);
        var last = first.AddMonths(1).AddDays(-1);

        // One load for the whole month, then classify every day in memory.
        var loaded = await LoadAsync(doctorId, serviceId, first, last, cancellationToken);
        if (loaded.IsFailure) return loaded.Error;
        var data = loaded.Value;

        var lead = LeadMinutes(data.Config, forReception);
        var days = new List<CalendarDay>(last.Day);

        for (var date = first; date <= last; date = date.AddDays(1))
        {
            var status = AvailabilityPlanner.ClassifyDay(
                date, data.DurationMinutes, data.Config, data.Now, lead,
                data.Schedules, data.TimeOffs, data.Appointments);

            days.Add(new CalendarDay(date, status));
        }

        return Result.Success<IReadOnlyList<CalendarDay>>(days);
    }

    public async Task<Result<SlotQuery>> BuildQueryAsync(
        int doctorId, int serviceId, DateOnly date, bool forReception, CancellationToken cancellationToken = default)
    {
        var loaded = await LoadAsync(doctorId, serviceId, date, date, cancellationToken);
        if (loaded.IsFailure) return loaded.Error;
        var data = loaded.Value;

        return AvailabilityPlanner.BuildQuery(
            date, data.DurationMinutes, data.Config, data.Now, LeadMinutes(data.Config, forReception),
            data.Schedules, data.TimeOffs, data.Appointments);
    }

    private static int LeadMinutes(ClinicConfig config, bool forReception) =>
        forReception ? 0 : config.MinBookingLeadMinutes;

    private sealed record AvailabilityData(
        ClinicConfig Config,
        int DurationMinutes,
        DateTime Now,
        List<DoctorSchedule> Schedules,
        List<DoctorTimeOff> TimeOffs,
        List<Appointment> Appointments);

    private async Task<Result<AvailabilityData>> LoadAsync(
        int doctorId, int serviceId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        var service = await db.Services.AsNoTracking()
            .Where(s => s.Id == serviceId && s.IsActive)
            .Select(s => new { s.DurationMinutes })
            .FirstOrDefaultAsync(ct);
        if (service is null) return Errors.Service.NotFound;

        var doctor = await db.Doctors.AsNoTracking()
            .Where(d => d.Id == doctorId && d.IsActive)
            .Select(d => new { Offers = d.Services.Any(s => s.Id == serviceId) })
            .FirstOrDefaultAsync(ct);
        if (doctor is null) return Errors.Doctor.NotFound;
        if (!doctor.Offers) return Errors.Appointment.ServiceNotOffered;

        var rangeStart = from.ToDateTime(TimeOnly.MinValue);
        var rangeEnd = to.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var activeMax = (byte)AppointmentStatus.CheckedIn;   // Pending, Confirmed, CheckedIn

        var schedules = await db.DoctorSchedules.AsNoTracking()
            .Where(s => s.DoctorId == doctorId)
            .ToListAsync(ct);

        // The doctor's own time off plus clinic-wide closures (DoctorId == null).
        var timeOffs = await db.DoctorTimeOffs.AsNoTracking()
            .Where(t => (t.DoctorId == doctorId || t.DoctorId == null)
                        && t.StartDateTime < rangeEnd && t.EndDateTime > rangeStart)
            .ToListAsync(ct);

        // Expired Pending rows are still returned here; the planner ignores them via BlocksSlot(now).
        var appointments = await db.Appointments.AsNoTracking()
            .Where(a => a.DoctorId == doctorId && a.Status <= activeMax
                        && a.StartDateTime < rangeEnd && a.EndDateTime > rangeStart)
            .ToListAsync(ct);

        var config = await settings.GetAsync(ct);

        return new AvailabilityData(config, service.DurationMinutes, clock.Now, schedules, timeOffs, appointments);
    }
}