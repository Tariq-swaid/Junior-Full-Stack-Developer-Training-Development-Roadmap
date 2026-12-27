using Clinic.Application.Availability;
using Clinic.Application.Settings;
using Clinic.Domain.Entities;
using Clinic.Domain.Enums;
using Xunit;

namespace Clinic.Application.Tests.Availability;

public class AvailabilityPlannerTests
{
    private static readonly ClinicConfig Cfg = ClinicConfig.Defaults;            // step 15, lead 60, horizon 60
    private static readonly DateOnly Sunday = new(2027, 1, 3);
    private static readonly DateOnly Monday = new(2027, 1, 4);
    private static readonly DateTime NowFriday = new(2027, 1, 1, 8, 0, 0);       // two days before Sunday

    private static DateTime At(DateOnly d, int h, int m = 0) => d.ToDateTime(new TimeOnly(h, m));

    private static DoctorSchedule Row(DateOnly d, int startH, int endH) => new()
    {
        DoctorId = 1,
        DayOfWeek = (byte)d.DayOfWeek,
        StartTime = new TimeOnly(startH, 0),
        EndTime = new TimeOnly(endH, 0)
    };

    private static DoctorTimeOff WholeDayOff(DateOnly d, int? doctorId) => new()
    {
        DoctorId = doctorId,
        StartDateTime = At(d, 0),
        EndDateTime = At(d, 0).AddDays(1)
    };

    private static Appointment Appt(DateOnly d, int startH, int endH, AppointmentStatus status, DateTime? expiresAt = null) => new()
    {
        DoctorId = 1,
        Status = (byte)status,
        StartDateTime = At(d, startH),
        EndDateTime = At(d, endH),
        ExpiresAt = expiresAt
    };

    private static DayStatus Classify(
        DateOnly date, DateTime now, IEnumerable<DoctorSchedule> schedules,
        IEnumerable<DoctorTimeOff>? off = null, IEnumerable<Appointment>? appts = null,
        int duration = 30, int lead = 60) =>
        AvailabilityPlanner.ClassifyDay(date, duration, Cfg, now, lead, schedules,
            off ?? Array.Empty<DoctorTimeOff>(), appts ?? Array.Empty<Appointment>());

    // ---------- BuildQuery ----------

    [Fact]
    public void BuildQuery_uses_the_schedule_of_that_weekday()
    {
        var rows = new[] { Row(Sunday, 9, 12) };

        var sunday = AvailabilityPlanner.BuildQuery(Sunday, 30, Cfg, NowFriday, 60, rows,
            Array.Empty<DoctorTimeOff>(), Array.Empty<Appointment>());
        var monday = AvailabilityPlanner.BuildQuery(Monday, 30, Cfg, NowFriday, 60, rows,
            Array.Empty<DoctorTimeOff>(), Array.Empty<Appointment>());

        Assert.Equal(new TimeOnly(9, 0), sunday.Schedule!.Start);
        Assert.True(monday.Schedule is null);
    }

    [Fact]
    public void BuildQuery_only_includes_appointments_that_still_block()
    {
        var appts = new[]
        {
            Appt(Sunday, 9, 10, AppointmentStatus.Confirmed),
            Appt(Sunday, 10, 11, AppointmentStatus.Cancelled),
            Appt(Sunday, 11, 12, AppointmentStatus.Pending, expiresAt: NowFriday.AddMinutes(-5))   // expired
        };

        var q = AvailabilityPlanner.BuildQuery(Sunday, 30, Cfg, NowFriday, 60,
            new[] { Row(Sunday, 9, 12) }, Array.Empty<DoctorTimeOff>(), appts);

        Assert.Equal(1, q.Busy.Count);
    }

    // ---------- ClassifyDay ----------

    [Fact]
    public void Dates_before_today_are_Past()
    {
        var yesterday = DateOnly.FromDateTime(NowFriday).AddDays(-1);

        Assert.Equal(DayStatus.Past, Classify(yesterday, NowFriday, new[] { Row(yesterday, 9, 12) }));
    }

    [Fact]
    public void Dates_beyond_the_horizon_are_OutOfRange()
    {
        var far = DateOnly.FromDateTime(NowFriday).AddDays(Cfg.BookingHorizonDays + 1);

        Assert.Equal(DayStatus.OutOfRange, Classify(far, NowFriday, new[] { Row(far, 9, 12) }));
    }

    [Fact]
    public void Day_without_working_hours_is_NotWorking()
    {
        Assert.Equal(DayStatus.NotWorking, Classify(Monday, NowFriday, new[] { Row(Sunday, 9, 12) }));
    }

    [Fact]
    public void Day_with_free_slots_is_Available()
    {
        Assert.Equal(DayStatus.Available, Classify(Sunday, NowFriday, new[] { Row(Sunday, 9, 12) }));
    }

    [Fact]
    public void Day_with_every_slot_taken_is_FullyBooked()
    {
        var appts = new[] { Appt(Sunday, 9, 10, AppointmentStatus.Confirmed) };

        Assert.Equal(DayStatus.FullyBooked, Classify(Sunday, NowFriday, new[] { Row(Sunday, 9, 10) }, appts: appts, duration: 60));
    }

    [Fact]
    public void Expired_pending_booking_does_not_fill_the_day()
    {
        var appts = new[] { Appt(Sunday, 9, 10, AppointmentStatus.Pending, expiresAt: NowFriday.AddMinutes(-5)) };

        Assert.Equal(DayStatus.Available, Classify(Sunday, NowFriday, new[] { Row(Sunday, 9, 10) }, appts: appts, duration: 60));
    }

    [Fact]
    public void Doctor_leave_covering_the_day_is_DoctorOnLeave()
    {
        var off = new[] { WholeDayOff(Sunday, doctorId: 1) };

        Assert.Equal(DayStatus.DoctorOnLeave, Classify(Sunday, NowFriday, new[] { Row(Sunday, 9, 12) }, off: off));
    }

    [Fact]
    public void Clinic_closure_is_ClinicClosed()
    {
        var off = new[] { WholeDayOff(Sunday, doctorId: null) };

        Assert.Equal(DayStatus.ClinicClosed, Classify(Sunday, NowFriday, new[] { Row(Sunday, 9, 12) }, off: off));
    }

    [Fact]
    public void Clinic_closure_wins_over_doctor_leave()
    {
        var off = new[] { WholeDayOff(Sunday, doctorId: 1), WholeDayOff(Sunday, doctorId: null) };

        Assert.Equal(DayStatus.ClinicClosed, Classify(Sunday, NowFriday, new[] { Row(Sunday, 9, 12) }, off: off));
    }

    [Fact]
    public void Partial_time_off_keeps_the_day_Available()
    {
        var off = new[]
        {
            new DoctorTimeOff { DoctorId = 1, StartDateTime = At(Sunday, 9), EndDateTime = At(Sunday, 10) }
        };

        Assert.Equal(DayStatus.Available, Classify(Sunday, NowFriday, new[] { Row(Sunday, 9, 12) }, off: off));
    }

    [Fact]
    public void Today_after_closing_time_is_Past_not_FullyBooked()
    {
        var evening = At(Sunday, 18);

        Assert.Equal(DayStatus.Past, Classify(Sunday, evening, new[] { Row(Sunday, 9, 12) }));
    }
}