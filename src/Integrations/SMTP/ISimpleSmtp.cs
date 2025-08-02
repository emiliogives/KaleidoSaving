using KaleidoSavingPlan.Core.Models.Logging;

namespace KaleidoSavingPlan.Core.Integrations.SMTP
{
    public interface ISimpleSmtp
    {
        Task SendEmailNotificationAsync(EmailNotification notification);
    }
}
