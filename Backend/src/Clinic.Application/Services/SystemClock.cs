using Clinic.Application.Abstractions;

namespace Clinic.Infrastructure.Services;


public sealed class SystemClock : IClock
{
    private static readonly TimeZoneInfo ClinicZone = ResolveZone();

    public DateTime Now
    {
        get
        {
            var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ClinicZone);
            // DATETIME2(0): keep whole seconds so values compare cleanly with stored ones.
            return new DateTime(local.Ticks - local.Ticks % TimeSpan.TicksPerSecond, DateTimeKind.Unspecified);
        }
    }

    public DateOnly Today => DateOnly.FromDateTime(Now);

    private static TimeZoneInfo ResolveZone()
    {
        foreach (var id in new[] { "Asia/Amman", "Jordan Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }
        return TimeZoneInfo.CreateCustomTimeZone("Amman", TimeSpan.FromHours(3), "Amman", "Amman");
    }
}