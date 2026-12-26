using Clinic.Application.Abstractions;
using Clinic.Application.Common;
using Clinic.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Auth;

public sealed class AuthService(IAppDbContext db, IPasswordHasher hasher, ITokenService tokens) : IAuthService
{
    // A valid hash that matches nothing: verified when the email is unknown so that an unknown email
    // and a wrong password take the same time (otherwise response time reveals which emails exist).
    private const string DummyHash = "$2a$11$Ex.vmRIQfPNDZrcdemgQuO7FblZ2kY4t8kFYAx/d7y8VYH6lZcvk.";

    public async Task<Result<LoginResult>> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var normalized = (email ?? string.Empty).Trim().ToLowerInvariant();

        var user = await db.Users.AsNoTracking()
            .Where(u => u.Email.ToLower() == normalized)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.PasswordHash,
                u.RoleId,
                u.IsActive,
                DoctorId = u.Doctor != null ? (int?)u.Doctor.Id : null
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            hasher.Verify(password ?? string.Empty, DummyHash);
            return Errors.Auth.InvalidCredentials;
        }

        if (!hasher.Verify(password ?? string.Empty, user.PasswordHash))
            return Errors.Auth.InvalidCredentials;

        // Only someone who knows the password learns that the account is disabled.
        if (!user.IsActive)
            return Errors.Auth.AccountDisabled;

        var role = (RoleType)user.RoleId;
        if (!Enum.IsDefined(role))
            return Errors.Auth.InvalidCredentials;

        var info = new StaffUserInfo(user.Id, user.FullName, user.Email, role, user.DoctorId);
        var token = tokens.CreateToken(info);

        return new LoginResult(token.Token, token.ExpiresAtUtc, info);
    }
}