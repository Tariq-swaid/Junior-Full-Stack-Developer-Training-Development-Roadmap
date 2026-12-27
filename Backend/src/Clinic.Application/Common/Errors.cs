namespace Clinic.Application.Common;

/// <summary>Catalog of known business errors. Add new ones here as use cases grow.</summary>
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

        public static readonly Error InvalidName =
            Error.Validation("Appointment.InvalidName", "Please enter your full name (2 to 100 characters).");

        public static readonly Error NoteTooLong =
            Error.Validation("Appointment.NoteTooLong", "The note is too long.");

        public static readonly Error Expired =
            Error.Conflict("Appointment.Expired", "This booking expired because it was not confirmed in time. Please book again.");

        public static readonly Error TooEarly =
            Error.Conflict("Appointment.TooEarly", "This action is only possible once the appointment time has started.");

        public static readonly Error SearchTooShort =
            Error.Validation("Appointment.SearchTooShort", "Enter at least 2 characters to search.");

        public static readonly Error NotAllowed =
            Error.Forbidden("Appointment.NotAllowed", "You are not allowed to perform this action.");
    }

    public static class Doctor
    {
        public static readonly Error NotFound = Error.NotFound("Doctor.NotFound", "Doctor not found.");
    }

    public static class Service
    {
        public static readonly Error NotFound = Error.NotFound("Service.NotFound", "Service not found.");
    }

    public static class Availability
    {
        public static readonly Error InvalidMonth =
            Error.Validation("Availability.InvalidMonth", "Invalid year or month.");
    }

    public static class Admin
    {
        public static readonly Error ServiceNameTaken =
            Error.Conflict("Service.NameTaken", "A service with this name already exists.");

        public static readonly Error EmailTaken =
            Error.Conflict("User.EmailTaken", "This email is already in use.");

        public static readonly Error UserNotFound =
            Error.NotFound("User.NotFound", "User not found.");

        public static readonly Error CannotDisableSelf =
            Error.Conflict("User.CannotDisableSelf", "You cannot disable your own account.");

        public static readonly Error UseDoctorEndpoint =
            Error.Conflict("User.UseDoctorEndpoint", "Doctor accounts are managed from the doctors screen.");

        public static readonly Error TimeOffNotFound =
            Error.NotFound("TimeOff.NotFound", "Time off not found.");
    }
}