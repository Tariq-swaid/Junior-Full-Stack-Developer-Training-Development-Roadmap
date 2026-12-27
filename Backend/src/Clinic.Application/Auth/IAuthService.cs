using Clinic.Application.Common;

namespace Clinic.Application.Auth;

public interface IAuthService
{
    Task<Result<LoginResult>> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
}