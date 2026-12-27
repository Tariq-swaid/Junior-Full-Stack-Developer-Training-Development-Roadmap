using Clinic.Application.Settings;
using Xunit;

namespace Clinic.Application.Tests.Admin;

public class ClinicConfigValidatorTests
{
    private static readonly ClinicConfig Good = ClinicConfig.Defaults with { ClinicWhatsappNumber = "962790000000" };

    [Fact]
    public void Defaults_are_valid()
    {
        Assert.True(ClinicConfigValidator.Validate(ClinicConfig.Defaults) is null);
        Assert.True(ClinicConfigValidator.Validate(Good) is null);
    }

    [Fact]
    public void Out_of_range_numbers_are_rejected()
    {
        Assert.True(ClinicConfigValidator.Validate(Good with { ConfirmationTimeoutMinutes = 0 }) is not null);
        Assert.True(ClinicConfigValidator.Validate(Good with { ConfirmationTimeoutMinutes = 2000 }) is not null);
        Assert.True(ClinicConfigValidator.Validate(Good with { CancellationCutoffHours = -1 }) is not null);
        Assert.True(ClinicConfigValidator.Validate(Good with { MinBookingLeadMinutes = -5 }) is not null);
        Assert.True(ClinicConfigValidator.Validate(Good with { MaxActiveAppointmentsPerPhone = 0 }) is not null);
        Assert.True(ClinicConfigValidator.Validate(Good with { SlotStepMinutes = 3 }) is not null);
        Assert.True(ClinicConfigValidator.Validate(Good with { BookingHorizonDays = 0 }) is not null);
    }

    [Fact]
    public void Whatsapp_number_may_be_empty_or_formatted_but_must_have_8_to_15_digits()
    {
        Assert.True(ClinicConfigValidator.Validate(Good with { ClinicWhatsappNumber = "" }) is null);
        Assert.True(ClinicConfigValidator.Validate(Good with { ClinicWhatsappNumber = "+962 79 000 0000" }) is null);
        Assert.True(ClinicConfigValidator.Validate(Good with { ClinicWhatsappNumber = "12345" }) is not null);
        Assert.True(ClinicConfigValidator.Validate(Good with { ClinicWhatsappNumber = "1234567890123456" }) is not null);
    }

    [Fact]
    public void Currency_must_be_three_letters()
    {
        Assert.True(ClinicConfigValidator.Validate(Good with { Currency = "usd" }) is null);
        Assert.True(ClinicConfigValidator.Validate(Good with { Currency = "JD" }) is not null);
        Assert.True(ClinicConfigValidator.Validate(Good with { Currency = "J0D" }) is not null);
    }

    [Fact]
    public void Digits_keeps_only_digits()
    {
        Assert.Equal("962790000000", ClinicConfigValidator.Digits("+962 (79) 000-0000"));
        Assert.Equal("", ClinicConfigValidator.Digits(null));
    }
}