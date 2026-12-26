using System.Text.RegularExpressions;
using Clinic.Application.Common;

namespace Clinic.Application.Admin;

internal static class AccountRules
{
    private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public static string NormalizeEmail(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();

    public static Error? Validate(string? fullName, string normalizedEmail, string? password)
    {
        var name = (fullName ?? string.Empty).Trim();
        if (name.Length is < 2 or > 100)
            return Error.Validation("User.InvalidName", "Full name must be 2 to 100 characters.");
        if (normalizedEmail.Length > 150 || !EmailPattern.IsMatch(normalizedEmail))
            return Error.Validation("User.InvalidEmail", "Enter a valid email address.");
        if (password is null || password.Length < 8 || password.Length > 72)   // 72 = BCrypt limit
            return Error.Validation("User.WeakPassword", "Password must be 8 to 72 characters.");
        return null;
    }
}