using Clinic.Application.Settings;
using Clinic.Domain.Entities;

namespace Clinic.Application.Availability;

public static class AvailabilityPlanner
{

    public static SlotQuery BuildQuery(
        DateOnly date,
        int serviceDurationMinutes,
        ClinicConfig config,
        DateTime now,
        int leadMinutes,
        IEnumerable<DoctorSchedule> schedules,
        IEnumerable<DoctorTimeOff> timeOffs,
        IEnumerable<Appointment> appointments)
    {
        var weekday = (byte)date.DayOfWeek;   // 0 = Sunday, same as the database
        var row = schedules.FirstOrDefault(s => s.DayOfWeek == weekday);

        WorkingDay? working = row is null
            ? null
            : new WorkingDay(row.StartTime, row.EndTime, row.BreakStart, row.BreakEnd);

        var off = timeOffs
            .Select(t => new TimeWindow(t.StartDateTime, t.EndDateTime))
            .ToList();

        var busy = appointments
            .Where(a => a.BlocksSlot(now))
            .Select(a => new TimeWindow(a.StartDateTime, a.EndDateTime))
            .ToList();

        return new SlotQuery(date, serviceDurationMinutes, config.SlotStepMinutes, now, leadMinutes, working, off, busy);
    }

    public static DayStatus ClassifyDay(
        DateOnly date,
        int serviceDurationMinutes,
        ClinicConfig config,
        DateTime now,
        int leadMinutes,
        IEnumerable<DoctorSchedule> schedules,
        IEnumerable<DoctorTimeOff> timeOffs,
        IEnumerable<Appointment> appointments)
    {
        var today = DateOnly.FromDateTime(now);
        if (date < today) return DayStatus.Past;
        if (date > today.AddDays(config.BookingHorizonDays)) return DayStatus.OutOfRange;

        var timeOffList = timeOffs.ToList();
        var q = BuildQuery(date, serviceDurationMinutes, config, now, leadMinutes, schedules, timeOffList, appointments);

        if (q.Schedule is null) return DayStatus.NotWorking;
        if (CountSlots(q) > 0) return DayStatus.Available;

        var clinicOff = timeOffList
            .Where(t => t.DoctorId is null)
            .Select(t => new TimeWindow(t.StartDateTime, t.EndDateTime))
            .ToList();

        var ignoringTime = q with { Now = date.ToDateTime(TimeOnly.MinValue), MinLeadMinutes = 0 };   

        if (CountSlots(ignoringTime with { Busy = Array.Empty<TimeWindow>(), TimeOff = clinicOff }) == 0)
            return DayStatus.ClinicClosed;

        if (CountSlots(ignoringTime with { Busy = Array.Empty<TimeWindow>() }) == 0)
            return DayStatus.DoctorOnLeave;

        if (CountSlots(ignoringTime) == 0)
            return DayStatus.FullyBooked;

        return DayStatus.Past;  
    }

    private static int CountSlots(SlotQuery q) => SlotCalculator.GetSlots(q).Count;
}