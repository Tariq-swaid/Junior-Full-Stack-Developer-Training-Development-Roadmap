using System.Globalization;
using Clinic.Application.Abstractions;
using Clinic.Domain.Constants;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Settings;

public sealed class SettingsService(IAppDbContext db) : ISettingsService
{
    public async Task<ClinicConfig> GetAsync(CancellationToken cancellationToken = default)
    {
        var map = await db.ClinicSettings
            .AsNoTracking()
            .ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue, cancellationToken);

        var d = ClinicConfig.Defaults;

        return new ClinicConfig(
            ConfirmationTimeoutMinutes: Int(map, SettingKeys.ConfirmationTimeoutMinutes, d.ConfirmationTimeoutMinutes, min: 1),
            CancellationCutoffHours: Int(map, SettingKeys.CancellationCutoffHours, d.CancellationCutoffHours, min: 0),
            MinBookingLeadMinutes: Int(map, SettingKeys.MinBookingLeadMinutes, d.MinBookingLeadMinutes, min: 0),
            MaxActiveAppointmentsPerPhone: Int(map, SettingKeys.MaxActiveAppointmentsPerPhone, d.MaxActiveAppointmentsPerPhone, min: 1),
            SlotStepMinutes: Int(map, SettingKeys.SlotStepMinutes, d.SlotStepMinutes, min: 5),
            BookingHorizonDays: Int(map, SettingKeys.BookingHorizonDays, d.BookingHorizonDays, min: 1),
            ClinicWhatsappNumber: map.GetValueOrDefault(SettingKeys.ClinicWhatsappNumber, d.ClinicWhatsappNumber),
            Currency: map.GetValueOrDefault(SettingKeys.Currency, d.Currency));
    }

    private static int Int(Dictionary<string, string> map, string key, int fallback, int min) =>
        map.TryGetValue(key, out var raw)
        && int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
        && value >= min
            ? value
            : fallback;
}