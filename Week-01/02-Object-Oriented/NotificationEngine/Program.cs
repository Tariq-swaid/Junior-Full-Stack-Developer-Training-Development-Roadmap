


using NotificationEngine;
using NotificationEngine.NotifierTypes;

public class Program
{
    public static void Main(string[] args)
    {
    

        var notificationService = new NotificationService();

        Console.WriteLine("== Notification Engine ==");

        while (true)
        { 
            Console.WriteLine("\n Main Menu");
            Console.WriteLine("1. Send Notification");
            Console.WriteLine("2. View Notification History");
            Console.WriteLine("3. Exit");

            string? choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1":
                    HandleSendNotification(notificationService);
                    break;
                case "2":
                    HandleViewHistory(notificationService);
                    break;
                case "3":
                    Console.WriteLine("Exiting Notification Engine. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid option. Please choose 1, 2, or 3.");
                    break;
            }

        }
    }


    // Handle sending notification
    private static void HandleSendNotification(NotificationService notificationService)
    {
        NotificationChannel channel = ReadChannel();
        Notifier notifier = CreateNotifier(channel);

        string recipientPrompt = channel switch
        {
            NotificationChannel.Email => "Enter recipient email (e.g. user@example.com): ",
            NotificationChannel.Sms => "Enter Jordanian mobile (e.g. 0791234567 or +962791234567): ",
            NotificationChannel.Push => "Enter device token (at least 4 chars, no spaces): ",
            _ => "Enter recipient: "
        };

        string recipient = ReadRequiredString(recipientPrompt, allowEmptyForValidationTest: true);
        string message = ReadRequiredString("Enter notification message: ", allowEmptyForValidationTest: true);
        NotificationResult result = notificationService.Dispatch(notifier, channel, recipient, message);
        if (result.IsSuccess)
        {
            WriteColoredLine($"Notification sent successfully to {recipient}.", ConsoleColor.Green);
        }
        else
        {
            WriteColoredLine($"Failed to send notification: {result.StatusMessage}", ConsoleColor.Red);
        }

    }
    private static string ReadRequiredString(string prompt, bool allowEmptyForValidationTest)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (input is not null)
            {
                if (allowEmptyForValidationTest || !string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }
            }

            Console.WriteLine("Input cannot be null. Please try again.");
        }
    }
    private static Notifier CreateNotifier(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new EmailNotifier(),
        NotificationChannel.Sms => new SmsNotifier(),
        NotificationChannel.Push => new PushNotifier(),
        _ => throw new ArgumentOutOfRangeException(nameof(channel))
    };
    private static NotificationChannel ReadChannel()
    {
        while (true)
        {
            Console.WriteLine("\nSelect Channel:");
            Console.WriteLine("1. Email");
            Console.WriteLine("2. SMS");
            Console.WriteLine("3. Push");
            Console.Write("Choice (1-3): ");

            string? input = Console.ReadLine()?.Trim();

            switch (input)
            {
                case "1":
                    return NotificationChannel.Email;
                case "2":
                    return NotificationChannel.Sms;
                case "3":
                    return NotificationChannel.Push;
                default:
                    Console.WriteLine("Invalid channel. Choose 1, 2, or 3.");
                    break;
            }
        }
    }



    // Handle viewing notification history
    private static void HandleViewHistory(NotificationService notificationService)
    {
        IReadOnlyList<NotificationRecord> records = notificationService.History;
        if (records.Count == 0)
        {
            Console.WriteLine("\nNo notifications have been sent yet.");
            return;
        }

        Console.WriteLine("\n--- Notification History ---");

        for (int i = 0; i < records.Count; i++)
        {
            NotificationRecord item = records[i];
            string statusLabel = item.IsSuccess ? "SENT" : "FAILED";
            ConsoleColor statusColor = item.IsSuccess ? ConsoleColor.Green : ConsoleColor.Red;

            Console.Write($"{i + 1}. [");
            WriteColoredLine($"{statusLabel}", statusColor);
            Console.Write($"{i + 1}. [");

            ConsoleColor prev = Console.ForegroundColor;
            Console.ForegroundColor = item.IsSuccess ? ConsoleColor.Green : ConsoleColor.Red;
            Console.Write(statusLabel);
            Console.ForegroundColor = prev;

            Console.WriteLine($"] [{item.Channel}] To: {item.Recipient}");
            Console.WriteLine($"   Message: \"{item.Message}\"");
            Console.WriteLine($"   Details: {item.Details} (UTC: {item.SentAtUtc:HH:mm:ss})");
        }
    }

    // Utility method to write colored text to the console
    private static void WriteColoredLine(string text, ConsoleColor color)
    {
        ConsoleColor previousColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = previousColor;
    }
}

