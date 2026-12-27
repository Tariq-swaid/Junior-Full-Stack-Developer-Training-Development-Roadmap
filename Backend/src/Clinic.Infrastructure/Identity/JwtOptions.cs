namespace Clinic.Infrastructure.Identity;

public sealed class JwtOptions
{
    public string Issuer { get; set; } = "DentalClinic";
    public string Audience { get; set; } = "DentalClinic.Staff";
    public string Key { get; set; } = string.Empty;       // at least 32 characters
    public int ExpiresMinutes { get; set; } = 480;        // one working day
}