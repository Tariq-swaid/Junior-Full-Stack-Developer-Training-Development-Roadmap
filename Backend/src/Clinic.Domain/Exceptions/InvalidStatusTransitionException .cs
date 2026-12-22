using Clinic.Domain.Enums;

namespace Clinic.Domain.Exceptions;

public class InvalidStatusTransitionException : DomainException
{
    public AppointmentStatus From { get; }
    public AppointmentStatus To { get; }

    public InvalidStatusTransitionException(AppointmentStatus from, AppointmentStatus to)
        : base($"Cannot change appointment status from {from} to {to}.")
    {
        From = from;
        To = to;
    }
}