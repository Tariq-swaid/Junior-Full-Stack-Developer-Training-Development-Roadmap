using Clinic.Application.Abstractions;
using Clinic.Application.Common;
using Clinic.Domain.Entities;
using Clinic.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Admin;

public sealed class StaffAdminService(IAppDbContext db, IPasswordHasher hasher, IClock clock) : IStaffAdminService
{
    public async Task<IReadOnlyList<StaffUserDto>> ListAsync(CancellationToken ct = default)
    {
        var rows = await db.Users.AsNoTracking()
            .OrderBy(u => u.RoleId).ThenBy(u => u.FullName)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.RoleId,
                u.IsActive,
                DoctorId = u.Doctor != null ? (int?)u.Doctor.Id : null
            })
            .ToListAsync(ct);

        return rows.Select(r => new StaffUserDto(r.Id, r.FullName, r.Email, (RoleType)r.RoleId, r.IsActive, r.DoctorId)).ToList();
    }

    public async Task<Result<StaffUserDto>> CreateAsync(CreateStaffRequest request, CancellationToken ct = default)
    {
        if (request.Role is not (RoleType.Receptionist or RoleType.Admin))
            return Error.Validation("User.InvalidRole", "Staff accounts can be Receptionist or Admin. Create doctors from the doctors screen.");

        var email = AccountRules.NormalizeEmail(request.Email);
        var invalid = AccountRules.Validate(request.FullName, email, request.Password);
        if (invalid is not null) return invalid;

        if (await db.Users.AsNoTracking().AnyAsync(u => u.Email.ToLower() == email, ct))
            return Errors.Admin.EmailTaken;

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = hasher.Hash(request.Password),
            RoleId = (byte)request.Role,
            IsActive = true,
            CreatedAt = clock.Now
        };
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        return new StaffUserDto(user.Id, user.FullName, user.Email, request.Role, true, null);
    }

    public async Task<Result<StaffUserDto>> SetActiveAsync(int userId, bool isActive, int actingUserId, CancellationToken ct = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null) return Errors.Admin.UserNotFound;

        if (user.RoleId == (byte)RoleType.Doctor) return Errors.Admin.UseDoctorEndpoint;
        if (!isActive && userId == actingUserId) return Errors.Admin.CannotDisableSelf;

        user.IsActive = isActive;
        await db.SaveChangesAsync(ct);

        return new StaffUserDto(user.Id, user.FullName, user.Email, (RoleType)user.RoleId, user.IsActive, null);
    }
}