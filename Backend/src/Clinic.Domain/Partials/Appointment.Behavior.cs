using Clinic.Domain.Enums;
using Clinic.Domain.Exceptions;
using Clinic.Domain.Rules;

namespace Clinic.Domain.Entities;   
public partial class Appointment
{
    public AppointmentStatus CurrentStatus => (AppointmentStatus)Status;
    public AppointmentSource CurrentSource => (AppointmentSource)Source;

    public bool CanChangeTo(AppointmentStatus target) =>
        AppointmentStatusRules.CanTransition(CurrentStatus, target);

    public void ChangeStatus(AppointmentStatus target, DateTime now)
    {
        if (!CanChangeTo(target))
            throw new InvalidStatusTransitionException(CurrentStatus, target);

        Status = (byte)target;
        UpdatedAt = now;
    }

    public bool BlocksSlot(DateTime now) => CurrentStatus switch
    {
        AppointmentStatus.Pending => ExpiresAt is null || ExpiresAt > now,
        AppointmentStatus.Confirmed or AppointmentStatus.CheckedIn => true,
        _ => false
    };

    public bool Overlaps(DateTime start, DateTime end) =>
        StartDateTime < end && EndDateTime > start;
}