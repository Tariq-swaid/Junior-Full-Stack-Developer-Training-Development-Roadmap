using Clinic.Application.Admin;
using Xunit;

namespace Clinic.Application.Tests.Admin;

public class ScheduleValidatorTests
{
    private static ScheduleDayDto Day(int dow, string start, string end, string? bs = null, string? be = null) =>
        new(dow, TimeOnly.Parse(start), TimeOnly.Parse(end), bs is null ? null : TimeOnly.Parse(bs), be is null ? null : TimeOnly.Parse(be));

    [Fact]
    public void A_normal_week_with_a_break_is_valid()
    {
        var days = new[] { Day(0, "09:00", "17:00", "13:00", "14:00"), Day(1, "09:00", "17:00"), Day(4, "10:00", "14:00") };

        Assert.True(ScheduleValidator.Validate(days) is null);
    }

    [Fact]
    public void An_empty_week_is_valid_the_doctor_simply_does_not_work()
    {
        Assert.True(ScheduleValidator.Validate(Array.Empty<ScheduleDayDto>()) is null);
    }

    [Fact]
    public void The_same_weekday_twice_is_rejected()
    {
        Assert.True(ScheduleValidator.Validate(new[] { Day(0, "09:00", "12:00"), Day(0, "14:00", "18:00") }) is not null);
    }

    [Fact]
    public void Weekday_out_of_range_is_rejected()
    {
        Assert.True(ScheduleValidator.Validate(new[] { Day(7, "09:00", "12:00") }) is not null);
        Assert.True(ScheduleValidator.Validate(new[] { Day(-1, "09:00", "12:00") }) is not null);
    }

    [Fact]
    public void End_must_be_after_start()
    {
        Assert.True(ScheduleValidator.Validate(new[] { Day(0, "17:00", "09:00") }) is not null);
        Assert.True(ScheduleValidator.Validate(new[] { Day(0, "09:00", "09:00") }) is not null);
    }

    [Fact]
    public void Break_needs_both_ends_and_must_sit_inside_the_hours()
    {
        Assert.True(ScheduleValidator.Validate(new[] { Day(0, "09:00", "17:00", "13:00", null) }) is not null);
        Assert.True(ScheduleValidator.Validate(new[] { Day(0, "09:00", "17:00", "14:00", "13:00") }) is not null);
        Assert.True(ScheduleValidator.Validate(new[] { Day(0, "09:00", "17:00", "08:00", "10:00") }) is not null);
        Assert.True(ScheduleValidator.Validate(new[] { Day(0, "09:00", "17:00", "16:00", "18:00") }) is not null);
    }
}