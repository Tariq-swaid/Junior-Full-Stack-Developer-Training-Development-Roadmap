using Clinic.Application.Admin;
using Clinic.Domain.Entities;
using Xunit;

namespace Clinic.Application.Tests.Admin;

public class ConflictRulesTests
{
    private static readonly DateOnly Sunday = new(2027, 1, 3);

    private static DateTime At(int h, int m = 0) => Sunday.ToDateTime(new TimeOnly(h, m));

    private static Appointment Appt(int startH, int startM, int minutes) => new()
    {
        StartDateTime = At(startH, startM),
        EndDateTime = At(startH, startM).AddMinutes(minutes)
    };

    private static DoctorSchedule[] Hours(int startH, int endH, int? breakStartH = null, int? breakEndH = null) => new[]
    {
        new DoctorSchedule
        {
            DayOfWeek = (byte)Sunday.DayOfWeek,
            StartTime = new TimeOnly(startH, 0),
            EndTime = new TimeOnly(endH, 0),
            BreakStart = breakStartH is { } b1 ? new TimeOnly(b1, 0) : null,
            BreakEnd = breakEndH is { } b2 ? new TimeOnly(b2, 0) : null
        }
    };

    private static readonly DoctorTimeOff[] NoLeave = Array.Empty<DoctorTimeOff>();

    [Fact]
    public void An_appointment_inside_the_hours_does_not_conflict()
    {
        Assert.False(ConflictRules.Conflicts(Appt(10, 0, 30), true, Hours(9, 17), NoLeave));
    }

    [Fact]
    public void A_disabled_doctor_conflicts_with_everything()
    {
        Assert.True(ConflictRules.Conflicts(Appt(10, 0, 30), false, Hours(9, 17), NoLeave));
    }

    [Fact]
    public void A_day_without_working_hours_conflicts()
    {
        Assert.True(ConflictRules.Conflicts(Appt(10, 0, 30), true, Array.Empty<DoctorSchedule>(), NoLeave));
    }

    [Fact]
    public void Starting_before_or_ending_after_the_hours_conflicts_but_touching_the_edge_does_not()
    {
        Assert.True(ConflictRules.Conflicts(Appt(8, 30, 30), true, Hours(9, 17), NoLeave));
        Assert.True(ConflictRules.Conflicts(Appt(16, 45, 30), true, Hours(9, 17), NoLeave));
        Assert.False(ConflictRules.Conflicts(Appt(9, 0, 30), true, Hours(9, 17), NoLeave));
        Assert.False(ConflictRules.Conflicts(Appt(16, 30, 30), true, Hours(9, 17), NoLeave));
    }

    [Fact]
    public void An_appointment_overlapping_the_break_conflicts()
    {
        var hours = Hours(9, 17, 13, 14);

        Assert.True(ConflictRules.Conflicts(Appt(12, 45, 30), true, hours, NoLeave));
        Assert.True(ConflictRules.Conflicts(Appt(13, 30, 30), true, hours, NoLeave));
        Assert.False(ConflictRules.Conflicts(Appt(12, 30, 30), true, hours, NoLeave));   // ends exactly at the break
        Assert.False(ConflictRules.Conflicts(Appt(14, 0, 30), true, hours, NoLeave));    // starts exactly after it
    }

    [Fact]
    public void Time_off_overlap_conflicts_and_adjacent_time_off_does_not()
    {
        var leave = new[] { new DoctorTimeOff { StartDateTime = At(10, 0), EndDateTime = At(12, 0) } };

        Assert.True(ConflictRules.Conflicts(Appt(11, 30, 30), true, Hours(9, 17), leave));
        Assert.True(ConflictRules.Conflicts(Appt(9, 45, 30), true, Hours(9, 17), leave));
        Assert.False(ConflictRules.Conflicts(Appt(9, 30, 30), true, Hours(9, 17), leave));
        Assert.False(ConflictRules.Conflicts(Appt(12, 0, 30), true, Hours(9, 17), leave));
    }
}