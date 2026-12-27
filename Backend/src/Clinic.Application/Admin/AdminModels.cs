using Clinic.Domain.Enums;

namespace Clinic.Application.Admin;

// ---- services
public sealed record SaveServiceRequest(string Name, int DurationMinutes, decimal Price);
public sealed record ServiceAdminDto(int Id, string Name, int DurationMinutes, decimal Price, bool IsActive);

// ---- doctors
public sealed record CreateDoctorRequest(
    string FullName, string Email, string Password, string Specialty, string? Bio, IReadOnlyCollection<int> ServiceIds);
public sealed record UpdateDoctorRequest(string FullName, string Specialty, string? Bio);
public sealed record DoctorAdminDto(
    int Id, int UserId, string FullName, string Email, string Specialty, string? Bio, bool IsActive, IReadOnlyList<int> ServiceIds);

// ---- weekly schedule (DayOfWeek: 0 = Sunday ... 6 = Saturday; times as "HH:mm:ss")
public sealed record ScheduleDayDto(int DayOfWeek, TimeOnly Start, TimeOnly End, TimeOnly? BreakStart, TimeOnly? BreakEnd);
public sealed record ScheduleSaveResult(IReadOnlyList<ScheduleDayDto> Days, int FlaggedAppointments);

// ---- time off (DoctorId null = the whole clinic is closed)
public sealed record CreateTimeOffRequest(int? DoctorId, DateTime StartDateTime, DateTime EndDateTime, string? Reason);
public sealed record TimeOffDto(int Id, int? DoctorId, string? DoctorName, DateTime StartDateTime, DateTime EndDateTime, string? Reason);
public sealed record TimeOffCreatedDto(TimeOffDto TimeOff, int AffectedAppointments);

// ---- staff accounts (doctors are created from the doctors screen)
public sealed record CreateStaffRequest(string FullName, string Email, string Password, RoleType Role);
public sealed record StaffUserDto(int Id, string FullName, string Email, RoleType Role, bool IsActive, int? DoctorId);