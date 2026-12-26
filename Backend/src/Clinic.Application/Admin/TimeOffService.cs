using Clinic.Application.Abstractions;
using Clinic.Application.Common;
using Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Admin;

public sealed class TimeOffService(
    IAppDbContext db,
    IClock clock,
    ITransactionRunner transactions,
    IRescheduleFlagService rescheduleFlags) : ITimeOffService
{
    public async Task<IReadOnlyList<TimeOffDto>> ListAsync(bool includePast, CancellationToken ct = default)
    {
        var now = clock.Now;

        var rows = await db.DoctorTimeOffs.AsNoTracking()
            .Where(t => includePast || t.EndDateTime > now)
            .OrderBy(t => t.StartDateTime)
            .Select(t => new
            {
                t.Id,
                t.DoctorId,
                DoctorName = t.Doctor != null ? t.Doctor.User.FullName : null,
                t.StartDateTime,
                t.EndDateTime,
                t.Reason
            })
            .ToListAsync(ct);

        return rows.Select(r => new TimeOffDto(r.Id, r.DoctorId, r.DoctorName, r.StartDateTime, r.EndDateTime, r.Reason)).ToList();
    }

    public async Task<Result<TimeOffCreatedDto>> CreateAsync(CreateTimeOffRequest request, int adminUserId, CancellationToken ct = default)
    {
        var start = Whole(request.StartDateTime);
        var end = Whole(request.EndDateTime);
        var now = clock.Now;

        if (end <= start)
            return Error.Validation("TimeOff.InvalidRange", "The end must be after the start.");
        if (end <= now)
            return Error.Validation("TimeOff.InPast", "Time off must end in the future.");

        var reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
        if (reason is { Length: > 200 })
            return Error.Validation("TimeOff.InvalidReason", "Reason can be up to 200 characters.");

        string? doctorName = null;
        if (request.DoctorId is int doctorId)
        {
            doctorName = await db.Doctors.AsNoTracking()
                .Where(d => d.Id == doctorId)
                .Select(d => d.User.FullName)
                .FirstOrDefaultAsync(ct);
            if (doctorName is null) return Errors.Doctor.NotFound;
        }

        return await transactions.RunAsync<Result<TimeOffCreatedDto>>(CatalogAdminService.AdminLockKey, async token =>
        {
            var timeOff = new DoctorTimeOff
            {
                DoctorId = request.DoctorId,
                StartDateTime = start,
                EndDateTime = end,
                Reason = reason,
                CreatedByUserId = adminUserId,
                CreatedAt = now
            };
            db.DoctorTimeOffs.Add(timeOff);
            await db.SaveChangesAsync(token);

            var flagged = await rescheduleFlags.RecomputeAsync(await DoctorIdsAsync(request.DoctorId, token), token);
            var affected = flagged.Count(a => a.Overlaps(start, end));

            var dto = new TimeOffDto(timeOff.Id, timeOff.DoctorId, doctorName, start, end, reason);
            return new TimeOffCreatedDto(dto, affected);
        }, ct);
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var timeOff = await db.DoctorTimeOffs.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (timeOff is null) return Errors.Admin.TimeOffNotFound;

        var doctorId = timeOff.DoctorId;

        await transactions.RunAsync(CatalogAdminService.AdminLockKey, async token =>
        {
            db.DoctorTimeOffs.Remove(timeOff);
            await db.SaveChangesAsync(token);

            await rescheduleFlags.RecomputeAsync(await DoctorIdsAsync(doctorId, token), token);
            return true;
        }, ct);

        return Result.Success();
    }

    /// <summary>A clinic-wide closure (no doctor) affects every doctor.</summary>
    private async Task<IReadOnlyCollection<int>> DoctorIdsAsync(int? doctorId, CancellationToken ct) =>
        doctorId is int id
            ? new[] { id }
            : await db.Doctors.AsNoTracking().Select(d => d.Id).ToListAsync(ct);

    private static DateTime Whole(DateTime t) => new(t.Ticks - t.Ticks % TimeSpan.TicksPerSecond);   // column is DATETIME2(0)
}