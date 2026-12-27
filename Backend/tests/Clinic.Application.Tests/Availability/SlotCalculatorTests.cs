using Clinic.Application.Availability;
using Xunit;

namespace Clinic.Application.Tests.Availability;

public class SlotCalculatorTests
{
    private static readonly DateOnly Day = new(2027, 1, 3);           // a Sunday
    private static readonly DateTime LongAgo = new(2026, 12, 1, 8, 0, 0);   // "now" well before the day

    private static DateTime T(int h, int m = 0) => Day.ToDateTime(new TimeOnly(h, m));
    private static TimeWindow W(int h1, int m1, int h2, int m2) => new(T(h1, m1), T(h2, m2));

    private static WorkingDay Hours(int startH, int endH) =>
        new(new TimeOnly(startH, 0), new TimeOnly(endH, 0));

    private static WorkingDay HoursWithBreak(int startH, int endH, int bsH, int beH) =>
        new(new TimeOnly(startH, 0), new TimeOnly(endH, 0), new TimeOnly(bsH, 0), new TimeOnly(beH, 0));

    private static SlotQuery Query(
        WorkingDay? schedule,
        int duration = 30,
        int step = 30,
        DateTime? now = null,
        int lead = 0,
        TimeWindow[]? timeOff = null,
        TimeWindow[]? busy = null) =>
        new(Day, duration, step, now ?? LongAgo, lead, schedule,
            timeOff ?? Array.Empty<TimeWindow>(), busy ?? Array.Empty<TimeWindow>());

    private static List<DateTime> Starts(SlotQuery q) =>
        SlotCalculator.GetSlots(q).Select(s => s.Start).ToList();

    [Fact]
    public void Generates_back_to_back_slots_for_the_whole_day()
    {
        var starts = Starts(Query(Hours(9, 12)));

        Assert.Equal(6, starts.Count);
        Assert.Equal(T(9), starts.First());
        Assert.Equal(T(11, 30), starts.Last());
    }

    [Fact]
    public void Step_can_be_smaller_than_the_service_duration()
    {
        var starts = Starts(Query(Hours(9, 11), duration: 45, step: 15));

        Assert.Equal(6, starts.Count);
        Assert.Equal(T(9), starts.First());
        Assert.Equal(T(10, 15), starts.Last());   // 10:15 + 45 min = 11:00 exactly
    }

    [Fact]
    public void Break_is_never_offered()
    {
        var starts = Starts(Query(HoursWithBreak(9, 17, 13, 14), duration: 60, step: 60));

        Assert.Equal(7, starts.Count);
        Assert.DoesNotContain(T(13), starts);
        Assert.Contains(T(12), starts);   // ends exactly when the break starts
        Assert.Contains(T(14), starts);   // starts exactly when the break ends
    }

    [Fact]
    public void Service_cannot_run_into_the_break()
    {
        var starts = Starts(Query(HoursWithBreak(9, 17, 13, 14), duration: 45, step: 15));

        Assert.Contains(T(12, 15), starts);        // 12:15-13:00 fits
        Assert.DoesNotContain(T(12, 30), starts);  // 12:30-13:15 overlaps the break
        Assert.DoesNotContain(T(13, 30), starts);  // inside the break
        Assert.Contains(T(14), starts);
    }

    [Fact]
    public void Doctor_not_working_that_day_has_no_slots()
    {
        Assert.Empty(SlotCalculator.GetSlots(Query(schedule: null)));
    }

    [Fact]
    public void Partial_time_off_removes_only_overlapping_slots()
    {
        var starts = Starts(Query(Hours(9, 13), timeOff: new[] { W(10, 0, 12, 0) }));

        Assert.Equal(4, starts.Count);
        Assert.Contains(T(9), starts);
        Assert.Contains(T(9, 30), starts);
        Assert.Contains(T(12), starts);
        Assert.Contains(T(12, 30), starts);
    }

    [Fact]
    public void Whole_day_closure_removes_everything()
    {
        var closed = new TimeWindow(T(0), T(0).AddDays(1));

        Assert.Empty(SlotCalculator.GetSlots(Query(Hours(9, 17), timeOff: new[] { closed })));
    }

    [Fact]
    public void Existing_appointment_blocks_partial_overlaps_not_just_the_same_start()
    {
        // Appointment 10:00-10:45, new service 30 min, step 15
        var starts = Starts(Query(Hours(9, 12), duration: 30, step: 15, busy: new[] { W(10, 0, 10, 45) }));

        Assert.Contains(T(9, 30), starts);         // ends at 10:00, touching is fine
        Assert.DoesNotContain(T(9, 45), starts);   // overlaps the first 15 minutes
        Assert.DoesNotContain(T(10, 0), starts);
        Assert.DoesNotContain(T(10, 15), starts);
        Assert.DoesNotContain(T(10, 30), starts);  // starts inside the appointment
        Assert.Contains(T(10, 45), starts);        // starts when it ends
    }

    [Fact]
    public void Slots_closer_than_the_lead_time_are_hidden()
    {
        // now 10:20 + 60 min lead = earliest 11:20; grid is 9:00 + 15k
        var starts = Starts(Query(Hours(9, 13), step: 15, now: T(10, 20), lead: 60));

        Assert.Equal(T(11, 30), starts.First());
        Assert.Equal(T(12, 30), starts.Last());
    }

    [Fact]
    public void Reception_can_book_with_no_lead_time()
    {
        var starts = Starts(Query(Hours(9, 13), step: 15, now: T(10, 20), lead: 0));

        Assert.Equal(T(10, 30), starts.First());   // 10:15 is already in the past
    }

    [Fact]
    public void Past_days_have_no_slots()
    {
        Assert.Empty(SlotCalculator.GetSlots(Query(Hours(9, 13), now: T(9).AddDays(1))));
    }

    [Fact]
    public void Last_slot_ends_exactly_at_closing_time()
    {
        var starts = Starts(Query(Hours(9, 10), duration: 60, step: 30));

        Assert.Equal(1, starts.Count);
        Assert.Equal(T(9), starts[0]);
    }

    [Fact]
    public void Service_longer_than_the_working_window_has_no_slots()
    {
        Assert.Empty(SlotCalculator.GetSlots(Query(Hours(9, 10), duration: 90)));
    }

    [Fact]
    public void Invalid_duration_or_step_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SlotCalculator.GetSlots(Query(Hours(9, 12), duration: 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => SlotCalculator.GetSlots(Query(Hours(9, 12), step: 0)));
    }

    [Fact]
    public void IsAvailable_agrees_with_the_generated_slots()
    {
        var q = Query(Hours(9, 12), busy: new[] { W(10, 0, 10, 30) });

        Assert.True(SlotCalculator.IsAvailable(q, T(9, 30)));
        Assert.False(SlotCalculator.IsAvailable(q, T(10, 0)));    // taken
        Assert.False(SlotCalculator.IsAvailable(q, T(10, 15)));   // not on the grid
        Assert.True(SlotCalculator.IsAvailable(q, T(10, 30)));
    }

    [Fact]
    public void Break_time_off_and_appointments_combine()
    {
        var q = Query(
            HoursWithBreak(9, 17, 13, 14),
            duration: 60, step: 60,
            timeOff: new[] { W(15, 0, 16, 0) },
            busy: new[] { W(9, 0, 10, 0) });

        var starts = Starts(q);

        Assert.Equal(5, starts.Count);   // 10, 11, 12, 14, 16
        Assert.DoesNotContain(T(9), starts);
        Assert.DoesNotContain(T(13), starts);
        Assert.DoesNotContain(T(15), starts);
        Assert.Contains(T(16), starts);
    }
}