namespace Clinic.Api.Contracts;

public sealed record SetActiveRequest(bool IsActive);

public sealed record SetServicesRequest(IReadOnlyCollection<int> ServiceIds);

public sealed record SaveScheduleRequest(IReadOnlyList<Clinic.Application.Admin.ScheduleDayDto> Days);