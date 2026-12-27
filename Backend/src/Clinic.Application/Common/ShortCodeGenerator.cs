using System.Security.Cryptography;

namespace Clinic.Application.Common;

/// <summary>
/// Short booking code for the WhatsApp message (e.g. K7M2QX).
/// No I, L, O, 0, 1 so it is easy to read and type. 31^6 ~ 887 million combinations.
/// Uniqueness is guaranteed by the UNIQUE index on Appointments.ShortCode:
/// the booking code retries with a new code if an insert collides.
/// </summary>
public static class ShortCodeGenerator
{
    private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    public const int Length = 6;

    public static string Generate() =>
        string.Create(Length, 0, static (span, _) =>
        {
            for (var i = 0; i < span.Length; i++)
                span[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        });
}