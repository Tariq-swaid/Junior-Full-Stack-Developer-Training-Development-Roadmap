namespace NotificationEngine.NotifierTypes;

public class PushNotifier : Notifier
{
    protected override bool IsValidRecipient(string recipient, out string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(recipient))
        {
            errorMessage = "Device token cannot be empty.";
            return false;
        }

        string trimmed = recipient.Trim();

        if (trimmed.Contains(' ') || trimmed.Length < 4)
        {
            errorMessage = "Invalid device token. Must be at least 4 characters with no spaces.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    protected override NotificationResult SendChannel(string recipient, string message)
    {
        return new NotificationResult(true, $"[SENT] Push to device [{recipient.Trim()}]: {message}");
    }
}