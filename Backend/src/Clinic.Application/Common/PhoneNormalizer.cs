using System.Text;

namespace Clinic.Application.Common;

/// <summary>
/// Normalizes Jordanian mobile numbers to +9627XXXXXXXX so the same person always maps
/// to the same Patients row. Accepts spaces, dashes, brackets and Arabic-Indic digits.
///   0791234567 / 791234567 / +962 79 123 4567 / 00962791234567 / ٠٧٩١٢٣٤٥٦٧  ->  +962791234567
/// </summary>
public static class PhoneNormalizer
{
    public static bool TryNormalize(string? input, out string normalized)
    {
        normalized = string.Empty;
        if (string.IsNullOrWhiteSpace(input)) return false;

        var digits = new StringBuilder(input.Length);
        foreach (var ch in input.Trim())
        {
            if (ch is >= '0' and <= '9') digits.Append(ch);
            else if (ch is >= '\u0660' and <= '\u0669') digits.Append((char)('0' + (ch - '\u0660')));   // Arabic-Indic
            else if (ch is >= '\u06F0' and <= '\u06F9') digits.Append((char)('0' + (ch - '\u06F0')));   // Extended Arabic-Indic
            else if (ch is ' ' or '-' or '(' or ')' or '.' or '+') continue;                            // allowed separators
            else return false;                                                                           // anything else is invalid
        }

        var d = digits.ToString();

        if (d.StartsWith("00962")) d = d[5..];
        else if (d.StartsWith("962")) d = d[3..];
        else if (d.StartsWith('0')) d = d[1..];

        // Jordanian mobile: 9 digits, starting with 77 / 78 / 79
        if (d.Length != 9 || d[0] != '7' || d[1] is not ('7' or '8' or '9')) return false;

        normalized = "+962" + d;
        return true;
    }
}