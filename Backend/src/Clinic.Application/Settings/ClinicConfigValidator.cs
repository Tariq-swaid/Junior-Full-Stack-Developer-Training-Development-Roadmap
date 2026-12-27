namespace Clinic.Application.Settings;

public static class ClinicConfigValidator
{
    /// <returns>A message for the first invalid value, or null when everything is acceptable.</returns>
    public static string? Validate(ClinicConfig c)
    {
        if (c.ConfirmationTimeoutMinutes is < 5 or > 1440) return "ConfirmationTimeoutMinutes must be between 5 and 1440.";
        if (c.CancellationCutoffHours is < 0 or > 72) return "CancellationCutoffHours must be between 0 and 72.";
        if (c.MinBookingLeadMinutes is < 0 or > 1440) return "MinBookingLeadMinutes must be between 0 and 1440.";
        if (c.MaxActiveAppointmentsPerPhone is < 1 or > 10) return "MaxActiveAppointmentsPerPhone must be between 1 and 10.";
        if (c.SlotStepMinutes is < 5 or > 60) return "SlotStepMinutes must be between 5 and 60.";
        if (c.BookingHorizonDays is < 1 or > 365) return "BookingHorizonDays must be between 1 and 365.";

        var digits = Digits(c.ClinicWhatsappNumber);
        if (digits.Length != 0 && (digits.Length < 8 || digits.Length > 15))
            return "ClinicWhatsappNumber must have 8 to 15 digits (or be empty).";

        var currency = (c.Currency ?? string.Empty).Trim();
        if (currency.Length != 3 || !currency.All(char.IsLetter)) return "Currency must be a 3-letter code such as JOD.";

        return null;
    }

    /// <summary>wa.me links need digits only, so the number is stored that way.</summary>
    public static string Digits(string? value) => new((value ?? string.Empty).Where(char.IsDigit).ToArray());
}