namespace NotificationEngine.NotifierTypes;

public class EmailNotifier : Notifier
{
    protected override bool IsValidRecipient(string recipient, out string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(recipient))
        {
            errorMessage = "Email address cannot be empty.";
            return false;
        }

        string trimmed = recipient.Trim();
        int atIndex = trimmed.IndexOf('@');
        int dotIndex = atIndex >= 0 ? trimmed.IndexOf('.', atIndex) : -1;

        if (atIndex <= 0 || dotIndex <= atIndex + 1 || dotIndex == trimmed.Length - 1)
        {
            errorMessage = "Invalid email address.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    protected override NotificationResult SendChannel(string recipient, string message)
    {
        return new NotificationResult(true, $"[SENT] Email to {recipient.Trim()}: {message}");
    }
}