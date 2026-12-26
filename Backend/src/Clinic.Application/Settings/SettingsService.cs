using System.Globalization;
using Clinic.Application.Abstractions;
using Clinic.Application.Common;
using Clinic.Domain.Entities;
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

    public async Task<Result<ClinicConfig>> UpdateAsync(ClinicConfig config, CancellationToken cancellationToken = default)
    {
        var problem = ClinicConfigValidator.Validate(config);
        if (problem is not null) return Error.Validation("Settings.Invalid", problem);

        var normalized = config with
        {
            ClinicWhatsappNumber = ClinicConfigValidator.Digits(config.ClinicWhatsappNumber),
            Currency = config.Currency.Trim().ToUpperInvariant()
        };

        var rows = await db.ClinicSettings.ToListAsync(cancellationToken);   // tracked: we update them

        void Set(string key, string value, string description)
        {
            var row = rows.FirstOrDefault(r => r.SettingKey == key);
            if (row is null)
                db.ClinicSettings.Add(new ClinicSetting { SettingKey = key, SettingValue = value, Description = description });
            else
                row.SettingValue = value;
        }

        Set(SettingKeys.ConfirmationTimeoutMinutes, normalized.ConfirmationTimeoutMinutes.ToString(CultureInfo.InvariantCulture), "Minutes before an unconfirmed (Pending) booking expires");
        Set(SettingKeys.CancellationCutoffHours, normalized.CancellationCutoffHours.ToString(CultureInfo.InvariantCulture), "Patients cannot cancel within this many hours of the appointment");
        Set(SettingKeys.MinBookingLeadMinutes, normalized.MinBookingLeadMinutes.ToString(CultureInfo.InvariantCulture), "Earliest bookable time from now");
        Set(SettingKeys.MaxActiveAppointmentsPerPhone, normalized.MaxActiveAppointmentsPerPhone.ToString(CultureInfo.InvariantCulture), "Max upcoming Pending/Confirmed appointments per phone number");
        Set(SettingKeys.SlotStepMinutes, normalized.SlotStepMinutes.ToString(CultureInfo.InvariantCulture), "Step used when generating available time slots");
        Set(SettingKeys.BookingHorizonDays, normalized.BookingHorizonDays.ToString(CultureInfo.InvariantCulture), "How many days ahead patients can book");
        Set(SettingKeys.ClinicWhatsappNumber, normalized.ClinicWhatsappNumber, "Number that receives the confirmation WhatsApp message (no +)");
        Set(SettingKeys.Currency, normalized.Currency, "Display currency");

        await db.SaveChangesAsync(cancellationToken);
        return normalized;
    }

    private static int Int(Dictionary<string, string> map, string key, int fallback, int min) =>
        map.TryGetValue(key, out var raw)
        && int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
        && value >= min
            ? value
            : fallback;
}