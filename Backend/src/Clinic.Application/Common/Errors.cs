namespace Clinic.Application.Common;

public static class Errors
{
    public static class Auth
    {
        public static readonly Error InvalidCredentials =
            Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password.");

        public static readonly Error AccountDisabled =
            Error.Forbidden("Auth.AccountDisabled", "This account is disabled.");
    }

    public static class Appointment
    {
        public static readonly Error NotFound =
            Error.NotFound("Appointment.NotFound", "Appointment not found.");

        public static readonly Error SlotTaken =
            Error.Conflict("Appointment.SlotTaken", "This time is no longer available. Please choose another time.");

        public static readonly Error InvalidTransition =
            Error.Conflict("Appointment.InvalidTransition", "This action is not allowed for the current appointment status.");

        public static readonly Error CancellationTooLate =
            Error.Conflict("Appointment.CancellationTooLate", "It is too late to cancel online. Please contact the clinic.");

        public static readonly Error TooManyActive =
            Error.Conflict("Appointment.TooManyActive", "This phone number already has the maximum number of upcoming appointments.");

        public static readonly Error OutsideBookingWindow =
            Error.Validation("Appointment.OutsideBookingWindow", "The selected time is outside the allowed booking window.");

        public static readonly Error ServiceNotOffered =
            Error.Validation("Appointment.ServiceNotOffered", "This doctor does not provide the selected service.");

        public static readonly Error InvalidPhone =
            Error.Validation("Appointment.InvalidPhone", "Please enter a valid Jordanian mobile number.");
    }

    public static class Doctor
    {
        public static readonly Error NotFound = Error.NotFound("Doctor.NotFound", "Doctor not found.");
    }

    public static class Service
    {
        public static readonly Error NotFound = Error.NotFound("Service.NotFound", "Service not found.");
    }
}