using Clinic.Domain.Enums;

namespace Clinic.Application.Auth;

/// <summary>The staff member as the frontend needs to know them.</summary>
public sealed record StaffUserInfo(int UserId, string FullName, string Email, RoleType Role, int? DoctorId);

public sealed record LoginResult(string Token, DateTime ExpiresAtUtc, StaffUserInfo User);