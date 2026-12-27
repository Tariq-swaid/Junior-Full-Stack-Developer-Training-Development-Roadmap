using Clinic.Domain.Enums;

namespace Clinic.Application.Appointments;

public sealed record BookAppointmentRequest(
    int DoctorId,
    int ServiceId,
    DateTime StartDateTime,
    string PatientName,
    string Phone,
    string? Note);

public sealed record StaffActor(int UserId, RoleType Role);

public sealed record AppointmentView(
    int Id,
    string ShortCode,
    Guid PublicToken,
    AppointmentStatus Status,         
    DateTime StartDateTime,
    DateTime EndDateTime,
    DateTime? ExpiresAt,
    int DoctorId,
    string DoctorName,
    int ServiceId,
    string ServiceName,
    decimal Price,
    string PatientName,
    string PatientPhone,
    string? PatientNote,
    bool NeedsReschedule,
    bool CanCancelOnline);

internal sealed record AppointmentRow(
    int Id,
    string ShortCode,
    Guid PublicToken,
    byte Status,
    DateTime StartDateTime,
    DateTime EndDateTime,
    DateTime? ExpiresAt,
    int DoctorId,
    string DoctorName,
    int ServiceId,
    string ServiceName,
    decimal Price,
    string PatientName,
    string PatientPhone,
    string? PatientNote,
    bool NeedsReschedule);