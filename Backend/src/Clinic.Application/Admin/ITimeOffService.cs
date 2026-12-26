using Clinic.Application.Common;

namespace Clinic.Application.Admin;

public interface ITimeOffService
{
    Task<IReadOnlyList<TimeOffDto>> ListAsync(bool includePast, CancellationToken ct = default);

    /// <summary>Adds time off and flags every upcoming appointment it hits as NeedsReschedule.</summary>
    Task<Result<TimeOffCreatedDto>> CreateAsync(CreateTimeOffRequest request, int adminUserId, CancellationToken ct = default);

    /// <summary>Removes time off and clears the flags that no longer apply.</summary>
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}