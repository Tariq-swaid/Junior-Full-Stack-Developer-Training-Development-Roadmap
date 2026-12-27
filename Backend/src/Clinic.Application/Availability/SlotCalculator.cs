namespace Clinic.Application.Availability;

public static class SlotCalculator
{
    public static IReadOnlyList<TimeSlot> GetSlots(SlotQuery query)
    {
        if (query.ServiceDurationMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(query), "Service duration must be positive.");
        if (query.StepMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(query), "Step must be positive.");

        if (query.Schedule is null)
            return [];

        var schedule = query.Schedule;
        var duration = TimeSpan.FromMinutes(query.ServiceDurationMinutes);
        var step = TimeSpan.FromMinutes(query.StepMinutes);

        var dayStart = query.Date.ToDateTime(schedule.Start);
        var dayEnd = query.Date.ToDateTime(schedule.End);
        var earliest = query.Now.AddMinutes(query.MinLeadMinutes);

        TimeWindow? breakWindow = null;
        if (schedule.BreakStart is { } bs && schedule.BreakEnd is { } be && be > bs)
            breakWindow = new TimeWindow(query.Date.ToDateTime(bs), query.Date.ToDateTime(be));

        var slots = new List<TimeSlot>();

        for (var start = dayStart; start + duration <= dayEnd; start += step)
        {
            if (start < earliest) continue;

            var end = start + duration;

            if (breakWindow is { } b && b.Overlaps(start, end)) continue;
            if (AnyOverlap(query.TimeOff, start, end)) continue;
            if (AnyOverlap(query.Busy, start, end)) continue;

            slots.Add(new TimeSlot(start, end));
        }

        return slots;
    }

    public static bool IsAvailable(SlotQuery query, DateTime start) =>
        GetSlots(query).Any(s => s.Start == start);

    private static bool AnyOverlap(IReadOnlyCollection<TimeWindow> windows, DateTime start, DateTime end)
    {
        foreach (var w in windows)
            if (w.Overlaps(start, end)) return true;
        return false;
    }
}