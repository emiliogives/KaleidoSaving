using KaleidoSavingPlan.Core.Integrations.SMTP;
using KaleidoSavingPlan.Core.Models.Logging;

namespace KaleidoSavingPlan.Core.Services.Implementations
{
    public class NotificationService(ISimpleSmtp simpleSmtp): INotificationService
    {
        public readonly ISimpleSmtp _simpleSmtp = simpleSmtp;

        public async Task SendNotificationAsync<T>(string message, LogLevel loglevel, string? eventDetails = null)
        {
            EmailNotification notification = new()
            {
                Sender = typeof(T).Name,
                InformationalLevel = loglevel,
                Message = message,
                EventDetails = eventDetails ?? string.Empty,
            };

            notification.Subject = $"{notification.AppName} - {notification.Sender}";

            await _simpleSmtp.SendEmailNotificationAsync(notification);
        }
    }
}
