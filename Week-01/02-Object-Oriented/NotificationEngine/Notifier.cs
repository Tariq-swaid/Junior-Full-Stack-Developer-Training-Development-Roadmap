using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationEngine
{
    public record NotificationResult(bool IsSuccess, string StatusMessage);
    public abstract class Notifier
    {
        public NotificationResult Notify(string recipient, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return new NotificationResult(false, "Message cannot be null or empty.");
            }

            if (!IsValidRecipient(recipient, out string recipientError))
            {
                return new NotificationResult(false, recipientError);
            }

            return SendChannel(recipient, message);
        }

        protected abstract bool IsValidRecipient(string recipient, out string errorMessage);

        protected abstract NotificationResult SendChannel(string recipient, string message);
    }
}
