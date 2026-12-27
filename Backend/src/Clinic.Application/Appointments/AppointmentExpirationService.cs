using Clinic.Application.Abstractions;
using Clinic.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Appointments;

/// <summary>
/// Called periodically by a background job (Infrastructure). Each appointment is expired under the same
/// doctor-day lock as bookings and confirmations, so a confirmation that wins the race is never overwritten.
/// </summary>
public sealed class AppointmentExpirationService(IAppDbContext db, IClock clock, ITransactionRunner transactions)
    : IAppointmentExpirationService
{
    private const byte PendingStatus = (byte)AppointmentStatus.Pending;

    public async Task<int> ExpireStaleAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.Now;

        var candidates = await db.Appointments.AsNoTracking()
            .Where(a => a.Status == PendingStatus && a.ExpiresAt != null && a.ExpiresAt < now)
            .Select(a => new { a.Id, a.DoctorId, a.StartDateTime })
            .ToListAsync(cancellationToken);

        var expired = 0;
        foreach (var c in candidates)
        {
            var id = c.Id;
            var key = AppointmentLocks.Key(c.DoctorId, DateOnly.FromDateTime(c.StartDateTime));

            expired += await transactions.RunAsync(key, async token =>
            {
                // Re-read inside the lock: it may have been confirmed or cancelled meanwhile.
                var a = await db.Appointments.FirstOrDefaultAsync(x => x.Id == id, token);
                if (a is null || a.CurrentStatus != AppointmentStatus.Pending) return 0;
                if (a.ExpiresAt is not { } expiresAt || expiresAt >= now) return 0;

                a.ChangeStatus(AppointmentStatus.Expired, now);
                AppointmentHistory.Add(db, a, PendingStatus, (byte)AppointmentStatus.Expired, null, now, "Confirmation timeout");
                await db.SaveChangesAsync(token);
                return 1;
            }, cancellationToken);
        }

        return expired;
    }
}