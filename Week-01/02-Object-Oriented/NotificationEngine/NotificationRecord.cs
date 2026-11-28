using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationEngine
{
    public record NotificationRecord(
     NotificationChannel Channel,
     string Recipient,
     string Message,
     bool IsSuccess,
     string Details,
     DateTime SentAtUtc
 );


}
