using System.Linq.Expressions;
using Clinic.Application.Abstractions;
using Clinic.Application.Availability;
using Clinic.Application.Common;
using Clinic.Application.Settings;
using Clinic.Domain.Entities;
using Clinic.Domain.Enums;
using Clinic.Domain.Rules;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Appointments;

public sealed class AppointmentService(
    IAppDbContext db,
    IAvailabilityService availability,
    ISettingsService settings,
    IClock clock,
    ITransactionRunner transactions) : IAppointmentService
{
    private const byte PendingStatus = (byte)AppointmentStatus.Pending;
    private const byte ActiveMaxStatus = (byte)AppointmentStatus.CheckedIn;   // Pending, Confirmed, CheckedIn

    // ------------------------------------------------------------------ Booking

    public async Task<Result<AppointmentView>> BookAsync(
        BookAppointmentRequest request, int? staffUserId, CancellationToken cancellationToken = default)
    {
        var name = request.PatientName?.Trim() ?? string.Empty;
        if (name.Length is < 2 or > 100) return Errors.Appointment.InvalidName;
        if (!PhoneNormalizer.TryNormalize(request.Phone, out var phone)) return Errors.Appointment.InvalidPhone;

        var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        if (note is { Length: > 300 }) return Errors.Appointment.NoteTooLong;

        var config = await settings.GetAsync(cancellationToken);
        var today = DateOnly.FromDateTime(clock.Now);
        var date = DateOnly.FromDateTime(request.StartDateTime);
        if (date < today || date > today.AddDays(config.BookingHorizonDays))
            return Errors.Appointment.OutsideBookingWindow;

        var key = AppointmentLocks.Key(request.DoctorId, date);
        return await transactions.RunAsync<Result<AppointmentView>>(
            key, token => BookInsideLockAsync(request, name, phone, note, staffUserId, config, date, token), cancellationToken);
    }

    private async Task<Result<AppointmentView>> BookInsideLockAsync(
        BookAppointmentRequest request, string name, string phone, string? note,
        int? staffUserId, ClinicConfig config, DateOnly date, CancellationToken ct)
    {
        var isStaff = staffUserId is not null;
        var now = clock.Now;
        var start = request.StartDateTime;

        // 1. Pending bookings past their deadline must not keep the slot (also protects the unique index).
        await ExpireStaleForDayAsync(request.DoctorId, date, now, ct);

        // 2. Validate with exactly the rules the patient saw when choosing the time.
        var queryResult = await availability.BuildQueryAsync(request.DoctorId, request.ServiceId, date, isStaff, ct);
        if (queryResult.IsFailure) return queryResult.Error;
        var query = queryResult.Value;

        if (!SlotCalculator.IsAvailable(query, start)) return Errors.Appointment.SlotTaken;

        // 3. The patient is identified by phone. An existing patient keeps the name already on file
        //    (anyone could type any name for a phone number, so we never overwrite it).
        var patient = await db.Patients.FirstOrDefaultAsync(p => p.Phone == phone, ct);
        var isNewPatient = patient is null;
        if (patient is null)
        {
            patient = new Patient { FullName = name, Phone = phone, CreatedAt = now };
            db.Patients.Add(patient);
        }

        // 4. Limit on upcoming bookings per phone (public only; families often share one number).
        if (!isStaff && !isNewPatient)
        {
            var patientId = patient.Id;
            var upcoming = await db.Appointments.AsNoTracking()
                .Where(a => a.PatientId == patientId && a.Status <= ActiveMaxStatus && a.EndDateTime > now)
                .ToListAsync(ct);

            if (upcoming.Count(a => a.BlocksSlot(now)) >= config.MaxActiveAppointmentsPerPhone)
                return Errors.Appointment.TooManyActive;
        }

        // 5. Create. Staff bookings are confirmed immediately; public ones wait for confirmation.
        var status = isStaff ? AppointmentStatus.Confirmed : AppointmentStatus.Pending;
        var appointment = new Appointment
        {
            Patient = patient,
            DoctorId = request.DoctorId,
            ServiceId = request.ServiceId,
            StartDateTime = start,
            EndDateTime = start.AddMinutes(query.ServiceDurationMinutes),
            Status = (byte)status,
            ShortCode = await NewShortCodeAsync(ct),
            PublicToken = Guid.NewGuid(),
            ExpiresAt = isStaff ? null : now.AddMinutes(config.ConfirmationTimeoutMinutes),
            Source = (byte)(isStaff ? AppointmentSource.Reception : AppointmentSource.Online),
            NeedsReschedule = false,
            PatientNote = note,
            CreatedByUserId = staffUserId,
            CreatedAt = now
        };
        db.Appointments.Add(appointment);

        AppointmentHistory.Add(db, appointment, null, (byte)status, staffUserId, now,
            isStaff ? "Booked by reception" : "Booked online");

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Safety net: the unique index rejected a duplicate. Report it as a taken slot only if
            // that really is the cause; anything else is a real error and must not be hidden.
            var taken = await db.Appointments.AsNoTracking().AnyAsync(
                a => a.DoctorId == request.DoctorId && a.StartDateTime == start && a.Status <= ActiveMaxStatus, ct);
            if (taken) return Errors.Appointment.SlotTaken;
            throw;
        }

        var view = await QueryViewAsync(a => a.Id == appointment.Id, config, now, ct);
        if (view is null) return Errors.Appointment.NotFound;
        return view;
    }

    private async Task ExpireStaleForDayAsync(int doctorId, DateOnly date, DateTime now, CancellationToken ct)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);

        var stale = await db.Appointments
            .Where(a => a.DoctorId == doctorId && a.Status == PendingStatus
                        && a.ExpiresAt != null && a.ExpiresAt < now
                        && a.StartDateTime < dayEnd && a.EndDateTime > dayStart)
            .ToListAsync(ct);

        if (stale.Count == 0) return;

        foreach (var a in stale)
        {
            a.ChangeStatus(AppointmentStatus.Expired, now);
            AppointmentHistory.Add(db, a, PendingStatus, (byte)AppointmentStatus.Expired, null, now, "Confirmation timeout");
        }
        await db.SaveChangesAsync(ct);
    }

    private async Task<string> NewShortCodeAsync(CancellationToken ct)
    {
        for (var i = 0; i < 10; i++)
        {
            var code = ShortCodeGenerator.Generate();
            if (!await db.Appointments.AsNoTracking().AnyAsync(a => a.ShortCode == code, ct))
                return code;
        }
        throw new InvalidOperationException("Could not generate a unique booking code.");
    }

    // ------------------------------------------------------------------ Patient link

    public async Task<Result<AppointmentView>> GetByTokenAsync(Guid publicToken, CancellationToken cancellationToken = default)
    {
        var config = await settings.GetAsync(cancellationToken);
        var view = await QueryViewAsync(a => a.PublicToken == publicToken, config, clock.Now, cancellationToken);
        if (view is null) return Errors.Appointment.NotFound;
        return view;
    }

    public Task<Result<AppointmentView>> CancelByTokenAsync(Guid publicToken, CancellationToken cancellationToken = default) =>
        TransitionAsync(a => a.PublicToken == publicToken, AppointmentStatus.Cancelled,
            userId: null, actor: null, note: null, cancellationToken);

    // ------------------------------------------------------------------ Staff actions

    public async Task<Result<AppointmentView>> ChangeStatusAsync(
        int appointmentId, AppointmentStatus target, StaffActor actor, string? note, CancellationToken cancellationToken = default)
    {
        if (!AppointmentPermissions.CanSetStatus(actor.Role, target)) return Errors.Appointment.NotAllowed;

        var trimmed = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        var maxLength = target == AppointmentStatus.Completed ? 1000 : 200;
        if (trimmed is not null && trimmed.Length > maxLength) return Errors.Appointment.NoteTooLong;

        return await TransitionAsync(a => a.Id == appointmentId, target, actor.UserId, actor, trimmed, cancellationToken);
    }

    // ------------------------------------------------------------------ Shared transition workflow

    private async Task<Result<AppointmentView>> TransitionAsync(
        Expression<Func<Appointment, bool>> selector,
        AppointmentStatus target,
        int? userId,
        StaffActor? actor,        // null = the patient using the private link
        string? note,
        CancellationToken ct)
    {
        // Find the doctor-day first (it decides the lock), then do the real work inside the lock.
        var peek = await db.Appointments.AsNoTracking()
            .Where(selector)
            .Select(a => new { a.Id, a.DoctorId, a.StartDateTime })
            .FirstOrDefaultAsync(ct);
        if (peek is null) return Errors.Appointment.NotFound;

        var key = AppointmentLocks.Key(peek.DoctorId, DateOnly.FromDateTime(peek.StartDateTime));
        var id = peek.Id;

        return await transactions.RunAsync<Result<AppointmentView>>(
            key, token => TransitionInsideLockAsync(id, target, userId, actor, note, token), ct);
    }

    private async Task<Result<AppointmentView>> TransitionInsideLockAsync(
        int id, AppointmentStatus target, int? userId, StaffActor? actor, string? note, CancellationToken ct)
    {
        var config = await settings.GetAsync(ct);
        var now = clock.Now;

        var appointment = await db.Appointments.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (appointment is null) return Errors.Appointment.NotFound;

        // A doctor may only act on their own appointments.
        if (actor is { Role: RoleType.Doctor })
        {
            var doctorUserId = actor.UserId;
            var doctorId = appointment.DoctorId;
            var owns = await db.Doctors.AsNoTracking().AnyAsync(d => d.Id == doctorId && d.UserId == doctorUserId, ct);
            if (!owns) return Errors.Appointment.NotAllowed;
        }

        // An unconfirmed booking past its deadline is dead: record that and refuse the action.
        if (appointment.CurrentStatus == AppointmentStatus.Pending && appointment.ExpiresAt is { } expiresAt && expiresAt < now)
        {
            appointment.ChangeStatus(AppointmentStatus.Expired, now);
            AppointmentHistory.Add(db, appointment, PendingStatus, (byte)AppointmentStatus.Expired, null, now, "Confirmation timeout");
            await db.SaveChangesAsync(ct);
            return Errors.Appointment.Expired;
        }

        if (!appointment.CanChangeTo(target)) return Errors.Appointment.InvalidTransition;

        // Only the patient is limited by the cancellation cutoff; staff can always cancel.
        if (actor is null && target == AppointmentStatus.Cancelled
            && appointment.StartDateTime - now < TimeSpan.FromHours(config.CancellationCutoffHours))
            return Errors.Appointment.CancellationTooLate;

        if (target == AppointmentStatus.NoShow && now < appointment.StartDateTime)
            return Errors.Appointment.TooEarly;

        var from = appointment.Status;
        appointment.ChangeStatus(target, now);

        string? historyNote = null;
        if (target == AppointmentStatus.Cancelled)
        {
            appointment.CancelledReason = actor is null ? "Cancelled by patient" : note;
            historyNote = appointment.CancelledReason;
        }
        else if (target == AppointmentStatus.Completed)
        {
            appointment.VisitNotes = note;   // medical notes are not copied into the history
        }

        AppointmentHistory.Add(db, appointment, from, (byte)target, userId, now, historyNote);
        await db.SaveChangesAsync(ct);

        var view = await QueryViewAsync(a => a.Id == id, config, now, ct);
        if (view is null) return Errors.Appointment.NotFound;
        return view;
    }

    // ------------------------------------------------------------------ Reading

    private async Task<AppointmentView?> QueryViewAsync(
        Expression<Func<Appointment, bool>> predicate, ClinicConfig config, DateTime now, CancellationToken ct)
    {
        var row = await db.Appointments.AsNoTracking()
            .Where(predicate)
            .Select(a => new AppointmentRow(
                a.Id, a.ShortCode, a.PublicToken, a.Status, a.StartDateTime, a.EndDateTime, a.ExpiresAt,
                a.DoctorId, a.Doctor.User.FullName, a.ServiceId, a.Service.Name, a.Service.Price,
                a.Patient.FullName, a.Patient.Phone, a.PatientNote, a.NeedsReschedule))
            .FirstOrDefaultAsync(ct);

        return row is null ? null : ToView(row, config, now);
    }

    private static AppointmentView ToView(AppointmentRow r, ClinicConfig config, DateTime now)
    {
        var status = (AppointmentStatus)r.Status;
        if (status == AppointmentStatus.Pending && r.ExpiresAt is { } expiresAt && expiresAt < now)
            status = AppointmentStatus.Expired;

        var canCancelOnline =
            AppointmentStatusRules.CanTransition(status, AppointmentStatus.Cancelled)
            && r.StartDateTime - now >= TimeSpan.FromHours(config.CancellationCutoffHours);

        return new AppointmentView(
            r.Id, r.ShortCode, r.PublicToken, status, r.StartDateTime, r.EndDateTime, r.ExpiresAt,
            r.DoctorId, r.DoctorName, r.ServiceId, r.ServiceName, r.Price,
            r.PatientName, r.PatientPhone, r.PatientNote, r.NeedsReschedule, canCancelOnline);
    }
}