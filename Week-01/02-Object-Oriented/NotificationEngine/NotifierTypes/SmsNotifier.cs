using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace NotificationEngine.NotifierTypes
{
    public class SmsNotifier : Notifier
    {
        private static readonly Regex JordanMobileRegex = new(
        @"^(?:\+962|00962|0)(7[789]\d{7})$",
        RegexOptions.Compiled);
        protected override bool IsValidRecipient(string recipient, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(recipient))
            {
                errorMessage = "Invalid Jordanian mobile number. Expected format: 07XXXXXXXX or +9627XXXXXXXX.";
                return false;
            }

            if (!JordanMobileRegex.IsMatch(recipient))
            {
                errorMessage = "Invalid SMS number.";
                return false;
            }

            errorMessage = string.Empty;
            return true;

        }

        protected override NotificationResult SendChannel(string recipient, string message)
        {
            string normalizedNumber = ToStandardJordanFormat(recipient);
            return new NotificationResult(true, $"[SENT] SMS to {normalizedNumber}: {message}");
        }



        // Helper methods for normalization and formatting
        private static string NormalizeRawInput(string input)
        {
            return input.Trim()
                .Replace(" ", string.Empty)
                .Replace("-", string.Empty)
                .Replace("(", string.Empty)
                .Replace(")", string.Empty);
        }

        private static string ToStandardJordanFormat(string recipient)
        {
            string cleaned = NormalizeRawInput(recipient);
            Match match = JordanMobileRegex.Match(cleaned);

            return match.Success ? $"+962{match.Groups[1].Value}" : cleaned;
        }
    }
}
