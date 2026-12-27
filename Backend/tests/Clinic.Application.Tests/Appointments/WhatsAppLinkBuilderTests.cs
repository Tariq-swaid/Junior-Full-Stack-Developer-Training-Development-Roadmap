using Clinic.Application.Appointments;
using Clinic.Domain.Enums;
using Xunit;

namespace Clinic.Application.Tests.Appointments;

public class WhatsAppLinkBuilderTests
{
    private static AppointmentView View() => new(
        Id: 1, ShortCode: "K7M2QX", PublicToken: Guid.NewGuid(), Status: AppointmentStatus.Pending,
        StartDateTime: new DateTime(2027, 1, 3, 10, 30, 0), EndDateTime: new DateTime(2027, 1, 3, 11, 0, 0),
        ExpiresAt: null, DoctorId: 1, DoctorName: "Dr. Layla", ServiceId: 1, ServiceName: "Check-up", Price: 10m,
        PatientName: "Sara", PatientPhone: "+962791234567", PatientNote: null, NeedsReschedule: false, CanCancelOnline: true);

    [Fact]
    public void Link_uses_digits_only_and_carries_the_booking_code()
    {
        var link = WhatsAppLinkBuilder.BuildConfirmation("+962 79 000 0000", View())!;

        Assert.True(link.StartsWith("https://wa.me/962790000000?text="));

        var text = Uri.UnescapeDataString(link.Substring(link.IndexOf("text=") + 5));
        Assert.True(text.Contains("K7M2QX"));
        Assert.True(text.Contains("Dr. Layla"));
        Assert.True(text.Contains("2027-01-03"));
        Assert.True(text.Contains("10:30"));
    }

    [Fact]
    public void No_link_when_the_clinic_number_is_not_configured()
    {
        Assert.True(WhatsAppLinkBuilder.BuildConfirmation("", View()) is null);
        Assert.True(WhatsAppLinkBuilder.BuildConfirmation("  +  ", View()) is null);
    }
}