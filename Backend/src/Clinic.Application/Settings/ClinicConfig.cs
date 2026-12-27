namespace Clinic.Application.Settings;

public sealed record ClinicConfig(
    int ConfirmationTimeoutMinutes,
    int CancellationCutoffHours,
    int MinBookingLeadMinutes,
    int MaxActiveAppointmentsPerPhone,
    int SlotStepMinutes,
    int BookingHorizonDays,
    string ClinicWhatsappNumber,
    string Currency)
{
    public static ClinicConfig Defaults { get; } = new(
        ConfirmationTimeoutMinutes: 120,
        CancellationCutoffHours: 2,
        MinBookingLeadMinutes: 60,
        MaxActiveAppointmentsPerPhone: 2,
        SlotStepMinutes: 15,
        BookingHorizonDays: 60,
        ClinicWhatsappNumber: string.Empty,
        Currency: "JOD");
}