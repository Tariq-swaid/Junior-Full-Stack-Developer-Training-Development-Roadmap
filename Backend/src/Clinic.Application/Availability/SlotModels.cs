namespace Clinic.Application.Availability;

public readonly record struct TimeWindow(DateTime Start, DateTime End)
{
    public bool Overlaps(DateTime start, DateTime end) => Start < end && End > start;
}

public readonly record struct TimeSlot(DateTime Start, DateTime End);

public sealed record WorkingDay(
    TimeOnly Start,
    TimeOnly End,
    TimeOnly? BreakStart = null,
    TimeOnly? BreakEnd = null);


public sealed record SlotQuery(   
    DateOnly Date,
    int ServiceDurationMinutes,
    int StepMinutes,
    DateTime Now,
    int MinLeadMinutes,
    WorkingDay? Schedule,
    IReadOnlyCollection<TimeWindow> TimeOff,
    IReadOnlyCollection<TimeWindow> Busy);