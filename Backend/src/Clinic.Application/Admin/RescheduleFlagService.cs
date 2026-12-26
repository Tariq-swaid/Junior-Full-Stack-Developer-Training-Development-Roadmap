using Clinic.Application.Abstractions;
using Clinic.Domain.Entities;
using Clinic.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Admin;

public sealed class RescheduleFlagService(IAppDbContext db, IClock clock) : IRescheduleFlagService
{
    private const byte ActiveMaxStatus = (byte)AppointmentStatus.CheckedIn;

    public async Task<IReadOnlyList<Appointment>> RecomputeAsync(
        IReadOnlyCollection<int> doctorIds, CancellationToken cancellationToken = default)
    {
        var now = clock.Now;
        var flagged = new List<Appointment>();

        foreach (var doctorId in doctorIds.Distinct())
        {
            var isActive = await db.Doctors.AsNoTracking()
                .Where(d => d.Id == doctorId)
                .Select(d => d.IsActive)
                .FirstOrDefaultAsync(cancellationToken);

            var schedules = await db.DoctorSchedules.AsNoTracking()
                .Where(s => s.DoctorId == doctorId)
                .ToListAsync(cancellationToken);

            var timeOffs = await db.DoctorTimeOffs.AsNoTracking()
                .Where(t => (t.DoctorId == doctorId || t.DoctorId == null) && t.EndDateTime > now)
                .ToListAsync(cancellationToken);

            // Tracked on purpose: we change NeedsReschedule on them.
            var appointments = await db.Appointments
                .Where(a => a.DoctorId == doctorId && a.Status <= ActiveMaxStatus && a.EndDateTime > now)
                .ToListAsync(cancellationToken);

            foreach (var appointment in appointments)
            {
                // A patient already in the clinic, or a booking that already expired, is not our concern.
                if (appointment.CurrentStatus == AppointmentStatus.CheckedIn || !appointment.BlocksSlot(now)) continue;

                var conflict = ConflictRules.Conflicts(appointment, isActive, schedules, timeOffs);
                appointment.NeedsReschedule = conflict;
                if (conflict) flagged.Add(appointment);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        return flagged;
    }
}