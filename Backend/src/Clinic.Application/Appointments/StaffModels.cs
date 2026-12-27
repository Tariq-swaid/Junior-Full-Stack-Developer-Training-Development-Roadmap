using Clinic.Domain.Enums;

namespace Clinic.Application.Appointments;

/// <summary>One line of the reception / doctor day list.</summary>
public sealed record StaffAppointmentItem(
    int Id,
    string ShortCode,
    AppointmentStatus Status,          // an unconfirmed Pending past its deadline is reported as Expired
    DateTime Start,
    DateTime End,
    DateTime? ExpiresAt,
    int DoctorId,
    string DoctorName,
    string ServiceName,
    int PatientId,
    string PatientName,
    string PatientPhone,
    string? PatientNote,
    string? VisitNotes,                // only filled for Doctor and Admin
    bool NeedsReschedule,
    AppointmentSource Source);

public sealed record PatientVisitItem(DateTime Start, string DoctorName, string ServiceName, string? VisitNotes);

internal sealed record StaffRow(
    int Id,
    string ShortCode,
    byte Status,
    DateTime StartDateTime,
    DateTime EndDateTime,
    DateTime? ExpiresAt,
    int DoctorId,
    string DoctorName,
    string ServiceName,
    int PatientId,
    string PatientName,
    string PatientPhone,
    string? PatientNote,
    string? VisitNotes,
    bool NeedsReschedule,
    byte Source);