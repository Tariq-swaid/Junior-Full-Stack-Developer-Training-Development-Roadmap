using Clinic.Domain.Entities;

namespace Clinic.Application.Admin;

/// <summary>
/// Decides whether an existing appointment no longer fits the clinic's availability
/// (doctor disabled, no hours that day, outside hours, inside the break, or hit by time off).
/// Pure, so it is fully unit-tested.
/// </summary>
public static class ConflictRules
{
    /// <param name="timeOffs">The doctor's time off AND clinic-wide closures.</param>
    public static bool Conflicts(
        Appointment appointment,
        bool doctorIsActive,
        IReadOnlyCollection<DoctorSchedule> schedules,
        IReadOnlyCollection<DoctorTimeOff> timeOffs)
    {
        if (!doctorIsActive) return true;

        var weekday = (byte)appointment.StartDateTime.DayOfWeek;
        var row = schedules.FirstOrDefault(s => s.DayOfWeek == weekday);
        if (row is null) return true;

        var date = DateOnly.FromDateTime(appointment.StartDateTime);
        if (appointment.StartDateTime < date.ToDateTime(row.StartTime) || appointment.EndDateTime > date.ToDateTime(row.EndTime))
            return true;

        if (row.BreakStart is { } breakStart && row.BreakEnd is { } breakEnd
            && appointment.Overlaps(date.ToDateTime(breakStart), date.ToDateTime(breakEnd)))
            return true;

        return timeOffs.Any(t => appointment.Overlaps(t.StartDateTime, t.EndDateTime));
    }
}