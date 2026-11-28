using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationEngine
{
    public class NotificationService
    {
        private readonly List<NotificationRecord> _history = [];
        public IReadOnlyList<NotificationRecord> History => _history.AsReadOnly();


        public NotificationResult Dispatch(Notifier notifier, NotificationChannel channel, string recipient, string message)
        { 
            
            var result = notifier.Notify(recipient, message);
            
            var record = new NotificationRecord(
                channel, recipient, message, result.IsSuccess, result.StatusMessage, DateTime.UtcNow);

            _history.Add(record);

            return result;

        }
    }
}
