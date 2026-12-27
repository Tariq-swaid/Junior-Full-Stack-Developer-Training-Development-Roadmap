using Clinic.Application.Appointments;
using Clinic.Domain.Enums;
using Xunit;

namespace Clinic.Application.Tests.Appointments;

public class AppointmentPermissionsTests
{
    private static readonly AppointmentStatus[] Manual =
    {
        AppointmentStatus.Confirmed, AppointmentStatus.CheckedIn, AppointmentStatus.Completed,
        AppointmentStatus.Cancelled, AppointmentStatus.NoShow
    };

    [Fact]
    public void Admin_can_set_every_manual_status()
    {
        foreach (var status in Manual)
            Assert.True(AppointmentPermissions.CanSetStatus(RoleType.Admin, status));
    }

    [Fact]
    public void Receptionist_manages_the_day_but_does_not_complete_visits()
    {
        Assert.True(AppointmentPermissions.CanSetStatus(RoleType.Receptionist, AppointmentStatus.Confirmed));
        Assert.True(AppointmentPermissions.CanSetStatus(RoleType.Receptionist, AppointmentStatus.CheckedIn));
        Assert.True(AppointmentPermissions.CanSetStatus(RoleType.Receptionist, AppointmentStatus.Cancelled));
        Assert.True(AppointmentPermissions.CanSetStatus(RoleType.Receptionist, AppointmentStatus.NoShow));
        Assert.False(AppointmentPermissions.CanSetStatus(RoleType.Receptionist, AppointmentStatus.Completed));
    }

    [Fact]
    public void Doctor_can_only_complete()
    {
        foreach (var status in Manual)
            Assert.Equal(status == AppointmentStatus.Completed, AppointmentPermissions.CanSetStatus(RoleType.Doctor, status));
    }

    [Fact]
    public void Nobody_can_set_Pending_or_Expired_by_hand()
    {
        foreach (var role in new[] { RoleType.Admin, RoleType.Receptionist, RoleType.Doctor })
        {
            Assert.False(AppointmentPermissions.CanSetStatus(role, AppointmentStatus.Pending));
            Assert.False(AppointmentPermissions.CanSetStatus(role, AppointmentStatus.Expired));
        }
    }
}