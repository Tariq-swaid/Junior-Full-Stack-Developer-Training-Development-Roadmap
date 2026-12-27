using Clinic.Domain.Entities;

namespace Clinic.Application.Admin;

public interface IRescheduleFlagService
{
    /// <summary>
    /// Re-checks every upcoming Pending/Confirmed appointment of these doctors against the current hours,
    /// time off and doctor status, and sets or clears NeedsReschedule accordingly (idempotent).
    /// Saves the changes. Returns the appointments that are flagged afterwards.
    /// </summary>
    Task<IReadOnlyList<Appointment>> RecomputeAsync(IReadOnlyCollection<int> doctorIds, CancellationToken cancellationToken = default);
}