using Clinic.Domain.Enums;
using static Clinic.Domain.Enums.AppointmentStatus;

namespace Clinic.Application.Appointments;

public static class AppointmentPermissions
{
    public static bool CanSetStatus(RoleType role, AppointmentStatus target) => role switch
    {
        RoleType.Admin => target is Confirmed or CheckedIn or Completed or Cancelled or NoShow,
        RoleType.Receptionist => target is Confirmed or CheckedIn or Cancelled or NoShow,
        RoleType.Doctor => target is Completed,
        _ => false
    };
}