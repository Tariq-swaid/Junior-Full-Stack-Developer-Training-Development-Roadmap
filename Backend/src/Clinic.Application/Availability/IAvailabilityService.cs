using Clinic.Application.Common;

namespace Clinic.Application.Availability;

public interface IAvailabilityService
{
    Task<Result<IReadOnlyList<TimeSlot>>> GetSlotsAsync(
        int doctorId, int serviceId, DateOnly date, bool forReception, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CalendarDay>>> GetCalendarAsync(
        int doctorId, int serviceId, int year, int month, bool forReception, CancellationToken cancellationToken = default);

    Task<Result<SlotQuery>> BuildQueryAsync(
        int doctorId, int serviceId, DateOnly date, bool forReception, CancellationToken cancellationToken = default);
}