namespace Clinic.Application.Admin;

public static class ScheduleValidator
{
    /// <returns>A message describing the first problem, or null when the schedule is valid.</returns>
    public static string? Validate(IReadOnlyList<ScheduleDayDto> days)
    {
        if (days.Select(d => d.DayOfWeek).Distinct().Count() != days.Count)
            return "Each weekday can appear only once.";

        foreach (var d in days)
        {
            if (d.DayOfWeek is < 0 or > 6)
                return "DayOfWeek must be between 0 (Sunday) and 6 (Saturday).";
            if (d.End <= d.Start)
                return $"Day {d.DayOfWeek}: the end time must be after the start time.";
            if ((d.BreakStart is null) != (d.BreakEnd is null))
                return $"Day {d.DayOfWeek}: set both the break start and the break end, or neither.";
            if (d.BreakStart is { } bs && d.BreakEnd is { } be && (be <= bs || bs < d.Start || be > d.End))
                return $"Day {d.DayOfWeek}: the break must be inside the working hours.";
        }

        return null;
    }
}