using System.ComponentModel.DataAnnotations;

namespace OrderFulfillment.Api.DTOs;

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password
);

public record RegisterDto(
    [Required, StringLength(120, MinimumLength = 2)] string FullName,
    [Required, EmailAddress, StringLength(150)] string Email,
    [Required, StringLength(100, MinimumLength = 6)] string Password
);
public record AuthResponseDto(
    string Token,
    DateTime ExpiresAt
);