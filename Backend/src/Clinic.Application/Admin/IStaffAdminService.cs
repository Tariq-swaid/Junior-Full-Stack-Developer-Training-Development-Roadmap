using Clinic.Application.Common;

namespace Clinic.Application.Admin;

public interface IStaffAdminService
{
    Task<IReadOnlyList<StaffUserDto>> ListAsync(CancellationToken ct = default);

    /// <summary>Creates a Receptionist or Admin account. Doctors are created from the doctors screen.</summary>
    Task<Result<StaffUserDto>> CreateAsync(CreateStaffRequest request, CancellationToken ct = default);

    Task<Result<StaffUserDto>> SetActiveAsync(int userId, bool isActive, int actingUserId, CancellationToken ct = default);
}