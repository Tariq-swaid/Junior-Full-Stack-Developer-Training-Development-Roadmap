using Clinic.Domain.Enums;
using static Clinic.Domain.Enums.AppointmentStatus;

namespace Clinic.Domain.Rules;


public static class AppointmentStatusRules
{
    private static readonly IReadOnlyDictionary<AppointmentStatus, AppointmentStatus[]> Allowed =
        new Dictionary<AppointmentStatus, AppointmentStatus[]>
        {
            [Pending] = [Confirmed, Cancelled, Expired],
            [Confirmed] = [CheckedIn, Cancelled, NoShow],
            [CheckedIn] = [Completed],
            [Completed] = [],
            [Cancelled] = [],
            [NoShow] = [],
            [Expired] = []
        };

    public static bool CanTransition(AppointmentStatus from, AppointmentStatus to) =>
        Allowed.TryGetValue(from, out var next) && next.Contains(to);

    public static IReadOnlyCollection<AppointmentStatus> GetAllowedNext(AppointmentStatus from) =>
        Allowed.TryGetValue(from, out var next) ? next : [];

    public static bool IsFinal(AppointmentStatus status) => GetAllowedNext(status).Count == 0;


    public static bool OccupiesSlot(AppointmentStatus status) =>
        status is Pending or Confirmed or CheckedIn;
}