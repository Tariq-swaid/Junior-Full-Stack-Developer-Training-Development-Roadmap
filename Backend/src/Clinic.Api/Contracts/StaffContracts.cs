using Clinic.Domain.Enums;

namespace Clinic.Api.Contracts;

public sealed record LoginRequest(string Email, string Password);

/// <summary>Status is a name: Confirmed, CheckedIn, Completed, Cancelled or NoShow.
/// Note is the cancellation reason (Cancelled) or the visit notes (Completed).</summary>
public sealed record ChangeStatusRequest(AppointmentStatus Status, string? Note);