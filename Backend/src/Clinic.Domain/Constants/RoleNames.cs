namespace Clinic.Domain.Constants;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Receptionist = "Receptionist";
    public const string Doctor = "Doctor";

    public const string AdminOrReceptionist = Admin + "," + Receptionist;
    public const string AdminOrDoctor = Admin + "," + Doctor;
}