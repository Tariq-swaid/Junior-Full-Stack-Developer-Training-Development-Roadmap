using Clinic.Api.Contracts;
using Clinic.Api.Extensions;
using Clinic.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using LoginRequest = Clinic.Api.Contracts.LoginRequest;

namespace Clinic.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(ApiServiceExtensions.LoginPolicy)]
    public async Task<ActionResult<LoginResult>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await auth.LoginAsync(request.Email, request.Password, ct);
        if (result.IsFailure) return result.Error.ToProblem();
        return Ok(result.Value);
    }

    /// <summary>Who am I: used by the frontend to restore the session and choose the right dashboard.</summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        var actor = User.ToStaffActor();
        if (actor is null) return Unauthorized();

        return Ok(new
        {
            userId = actor.UserId,
            name = User.FindFirstValue(ClaimTypes.Name),
            role = actor.Role.ToString()
        });
    }
}