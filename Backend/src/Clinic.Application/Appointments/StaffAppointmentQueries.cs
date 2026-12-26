using System.Linq.Expressions;
using Clinic.Application.Abstractions;
using Clinic.Application.Common;
using Clinic.Domain.Entities;
using Clinic.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Appointments;

public sealed class StaffAppointmentQueries(IAppDbContext db, IClock clock) : IStaffAppointmentQueries
{
    private const byte ActiveMaxStatus = (byte)AppointmentStatus.CheckedIn;
    private const byte CompletedStatus = (byte)AppointmentStatus.Completed;
    private const int SearchLimit = 50;

    private static readonly Expression<Func<Appointment, StaffRow>> ToRow = a => new StaffRow(
        a.Id, a.ShortCode, a.Status, a.StartDateTime, a.EndDateTime, a.ExpiresAt,
        a.DoctorId, a.Doctor.User.FullName, a.Service.Name,
        a.PatientId, a.Patient.FullName, a.Patient.Phone, a.PatientNote, a.VisitNotes,
        a.NeedsReschedule, a.Source);

    public async Task<Result<IReadOnlyList<StaffAppointmentItem>>> GetDayAsync(
        StaffActor actor, DateOnly date, int? doctorId, CancellationToken cancellationToken = default)
    {
        var scope = await ScopeAsync(actor, doctorId, cancellationToken);
        if (!scope.Allowed) return Errors.Appointment.NotAllowed;

        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);

        var query = db.Appointments.AsNoTracking()
            .Where(a => a.StartDateTime >= dayStart && a.StartDateTime < dayEnd);

        if (scope.DoctorId is int onlyDoctor)
            query = query.Where(a => a.DoctorId == onlyDoctor);

        var rows = await query.OrderBy(a => a.StartDateTime).Select(ToRow).ToListAsync(cancellationToken);
        return Items(rows, actor);
    }

    public async Task<Result<IReadOnlyList<StaffAppointmentItem>>> SearchAsync(
        StaffActor actor, string term, CancellationToken cancellationToken = default)
    {
        if (actor.Role == RoleType.Doctor) return Errors.Appointment.NotAllowed;

        var text = (term ?? string.Empty).Trim();
        if (text.Length < 2) return Errors.Appointment.SearchTooShort;

        var code = text.ToUpperInvariant();
        string? exactPhone = PhoneNormalizer.TryNormalize(text, out var normalized) ? normalized : null;
        var digits = new string(text.Where(char.IsDigit).ToArray());
        var useDigits = digits.Length >= 4;                         // "4567" finds +962791234567

        var rows = await db.Appointments.AsNoTracking()
            .Where(a => a.ShortCode == code
                        || (exactPhone != null && a.Patient.Phone == exactPhone)
                        || (useDigits && a.Patient.Phone.Contains(digits))
                        || a.Patient.FullName.Contains(text))
            .OrderByDescending(a => a.StartDateTime)
            .Take(SearchLimit)
            .Select(ToRow)
            .ToListAsync(cancellationToken);

        return Items(rows, actor);
    }

    public async Task<Result<IReadOnlyList<StaffAppointmentItem>>> GetNeedsRescheduleAsync(
        StaffActor actor, CancellationToken cancellationToken = default)
    {
        if (actor.Role == RoleType.Doctor) return Errors.Appointment.NotAllowed;

        var now = clock.Now;
        var rows = await db.Appointments.AsNoTracking()
            .Where(a => a.NeedsReschedule && a.Status <= ActiveMaxStatus && a.StartDateTime > now)
            .OrderBy(a => a.StartDateTime)
            .Select(ToRow)
            .ToListAsync(cancellationToken);

        return Items(rows, actor);
    }

    public async Task<Result<IReadOnlyList<PatientVisitItem>>> GetPatientVisitsAsync(
        StaffActor actor, int patientId, CancellationToken cancellationToken = default)
    {
        if (actor.Role == RoleType.Receptionist) return Errors.Appointment.NotAllowed;   // medical notes

        var scope = await ScopeAsync(actor, null, cancellationToken);
        if (!scope.Allowed) return Errors.Appointment.NotAllowed;

        var query = db.Appointments.AsNoTracking()
            .Where(a => a.PatientId == patientId && a.Status == CompletedStatus);

        if (scope.DoctorId is int onlyDoctor)
            query = query.Where(a => a.DoctorId == onlyDoctor);

        var rows = await query
            .OrderByDescending(a => a.StartDateTime)
            .Take(SearchLimit)
            .Select(a => new { a.StartDateTime, DoctorName = a.Doctor.User.FullName, ServiceName = a.Service.Name, a.VisitNotes })
            .ToListAsync(cancellationToken);

        IReadOnlyList<PatientVisitItem> visits = rows
            .Select(r => new PatientVisitItem(r.StartDateTime, r.DoctorName, r.ServiceName, r.VisitNotes))
            .ToList();
        return Result.Success(visits);
    }

    /// <summary>A doctor is pinned to their own doctor record; everyone else may choose.</summary>
    private async Task<(bool Allowed, int? DoctorId)> ScopeAsync(StaffActor actor, int? requestedDoctorId, CancellationToken ct)
    {
        if (actor.Role != RoleType.Doctor) return (true, requestedDoctorId);

        var userId = actor.UserId;
        var own = await db.Doctors.AsNoTracking()
            .Where(d => d.UserId == userId)
            .Select(d => (int?)d.Id)
            .FirstOrDefaultAsync(ct);

        return own is null ? (false, null) : (true, own);
    }

    private Result<IReadOnlyList<StaffAppointmentItem>> Items(List<StaffRow> rows, StaffActor actor)
    {
        var now = clock.Now;
        var canSeeMedicalNotes = actor.Role is RoleType.Doctor or RoleType.Admin;

        IReadOnlyList<StaffAppointmentItem> items = rows.Select(r =>
        {
            var status = (AppointmentStatus)r.Status;
            if (status == AppointmentStatus.Pending && r.ExpiresAt is { } expiresAt && expiresAt < now)
                status = AppointmentStatus.Expired;

            return new StaffAppointmentItem(
                r.Id, r.ShortCode, status, r.StartDateTime, r.EndDateTime, r.ExpiresAt,
                r.DoctorId, r.DoctorName, r.ServiceName, r.PatientId, r.PatientName, r.PatientPhone,
                r.PatientNote, canSeeMedicalNotes ? r.VisitNotes : null, r.NeedsReschedule, (AppointmentSource)r.Source);
        }).ToList();

        return Result.Success(items);
    }
}