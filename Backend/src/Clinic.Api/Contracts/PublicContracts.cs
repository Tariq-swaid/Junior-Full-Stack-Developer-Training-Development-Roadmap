using Clinic.Application.Appointments;
using Clinic.Domain.Enums;

namespace Clinic.Api.Contracts;

public sealed record BookingRequest(
    int DoctorId,
    int ServiceId,
    DateTime StartDateTime,
    string PatientName,
    string Phone,
    string? Note);

public sealed record PublicAppointmentDto(
    string ShortCode,
    Guid Token,
    AppointmentStatus Status,
    DateTime Start,
    DateTime End,
    DateTime? ExpiresAt,
    string DoctorName,
    string ServiceName,
    decimal Price,
    string PatientName,
    string MaskedPhone,
    string? PatientNote,
    bool CanCancel,
    string? WhatsAppConfirmationLink)
{
    public static PublicAppointmentDto From(AppointmentView v, string? whatsAppLink) => new(
        v.ShortCode, v.PublicToken, v.Status, v.StartDateTime, v.EndDateTime, v.ExpiresAt,
        v.DoctorName, v.ServiceName, v.Price, v.PatientName, MaskPhone(v.PatientPhone),
        v.PatientNote, v.CanCancelOnline, whatsAppLink);

    /// <summary>+962791234567 becomes +96279****567.</summary>
    public static string MaskPhone(string phone) =>
        phone.Length < 9 ? new string('*', phone.Length) : phone[..6] + new string('*', phone.Length - 9) + phone[^3..];
}