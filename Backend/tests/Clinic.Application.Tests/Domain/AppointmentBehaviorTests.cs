using Clinic.Domain.Entities;
using Clinic.Domain.Enums;
using Clinic.Domain.Exceptions;
using Xunit;

namespace Clinic.Application.Tests.Domain;

public class AppointmentBehaviorTests
{
    private static readonly DateTime Now = new(2027, 1, 3, 10, 0, 0);

    private static Appointment Make(AppointmentStatus status, DateTime? expiresAt = null) => new()
    {
        Status = (byte)status,
        StartDateTime = Now.AddDays(1),
        EndDateTime = Now.AddDays(1).AddMinutes(30),
        ExpiresAt = expiresAt
    };

    [Fact]
    public void Pending_before_expiry_blocks_the_slot()
    {
        Assert.True(Make(AppointmentStatus.Pending, Now.AddMinutes(30)).BlocksSlot(Now));
    }

    [Fact]
    public void Pending_after_expiry_no_longer_blocks_even_if_not_marked_Expired_yet()
    {
        Assert.False(Make(AppointmentStatus.Pending, Now.AddMinutes(-1)).BlocksSlot(Now));
    }

    [Fact]
    public void Confirmed_and_CheckedIn_block_the_slot()
    {
        Assert.True(Make(AppointmentStatus.Confirmed).BlocksSlot(Now));
        Assert.True(Make(AppointmentStatus.CheckedIn).BlocksSlot(Now));
    }

    [Fact]
    public void Final_statuses_do_not_block_the_slot()
    {
        Assert.False(Make(AppointmentStatus.Completed).BlocksSlot(Now));
        Assert.False(Make(AppointmentStatus.Cancelled).BlocksSlot(Now));
        Assert.False(Make(AppointmentStatus.NoShow).BlocksSlot(Now));
        Assert.False(Make(AppointmentStatus.Expired).BlocksSlot(Now));
    }

    [Fact]
    public void ChangeStatus_updates_status_and_timestamp()
    {
        var a = Make(AppointmentStatus.Pending);

        a.ChangeStatus(AppointmentStatus.Confirmed, Now);

        Assert.Equal(AppointmentStatus.Confirmed, a.CurrentStatus);
        Assert.Equal<DateTime?>(Now, a.UpdatedAt);
    }

    [Fact]
    public void ChangeStatus_rejects_an_invalid_transition_and_keeps_the_old_status()
    {
        var a = Make(AppointmentStatus.Completed);

        Assert.Throws<InvalidStatusTransitionException>(() => a.ChangeStatus(AppointmentStatus.Confirmed, Now));
        Assert.Equal(AppointmentStatus.Completed, a.CurrentStatus);
    }

    [Fact]
    public void Touching_time_ranges_do_not_overlap()
    {
        var a = Make(AppointmentStatus.Confirmed);   // starts Now+1d, 30 min

        Assert.False(a.Overlaps(a.StartDateTime.AddMinutes(-30), a.StartDateTime));
        Assert.False(a.Overlaps(a.EndDateTime, a.EndDateTime.AddMinutes(30)));
        Assert.True(a.Overlaps(a.StartDateTime.AddMinutes(10), a.EndDateTime.AddMinutes(10)));
    }
}