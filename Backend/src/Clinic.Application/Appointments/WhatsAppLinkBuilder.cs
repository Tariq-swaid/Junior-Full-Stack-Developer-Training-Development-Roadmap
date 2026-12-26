using System.Globalization;

namespace Clinic.Application.Appointments;

/// <summary>
/// Builds the wa.me link that opens WhatsApp with a ready confirmation message to the clinic.
/// The reception reads the booking code from this message and confirms the appointment by hand.
/// </summary>
public static class WhatsAppLinkBuilder
{
    /// <returns>The link, or null when the clinic WhatsApp number is not configured.</returns>
    public static string? BuildConfirmation(string clinicNumber, AppointmentView appointment)
    {
        var digits = new string(clinicNumber.Where(char.IsDigit).ToArray());   // wa.me wants digits only, no +
        if (digits.Length == 0) return null;

        var date = appointment.StartDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var time = appointment.StartDateTime.ToString("HH:mm", CultureInfo.InvariantCulture);

        var text = $"مرحباً، أود تأكيد موعدي مع {appointment.DoctorName} بتاريخ {date} الساعة {time}. رمز الحجز: {appointment.ShortCode}";

        return $"https://wa.me/{digits}?text={Uri.EscapeDataString(text)}";
    }
}