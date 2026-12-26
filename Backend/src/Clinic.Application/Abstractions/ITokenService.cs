using Clinic.Application.Auth;

namespace Clinic.Application.Abstractions;

public interface ITokenService
{
    TokenResult CreateToken(StaffUserInfo user);
}

public sealed record TokenResult(string Token, DateTime ExpiresAtUtc);