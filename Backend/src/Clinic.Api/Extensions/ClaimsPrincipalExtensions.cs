using System.Security.Claims;
using Clinic.Application.Appointments;
using Clinic.Domain.Enums;

namespace Clinic.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>The logged-in staff member from the JWT claims, or null if the claims are missing or invalid.</summary>
    public static StaffActor? ToStaffActor(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = user.FindFirstValue(ClaimTypes.Role);

        if (!int.TryParse(id, out var userId)) return null;
        if (!Enum.TryParse<RoleType>(role, ignoreCase: true, out var parsed) || !Enum.IsDefined(parsed)) return null;

        return new StaffActor(userId, parsed);
    }
}