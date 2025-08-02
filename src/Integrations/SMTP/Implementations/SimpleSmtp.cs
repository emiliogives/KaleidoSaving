using System.Text;
using System.Net.Mail;
using System.Net;
using KaleidoSavingPlan.Core.Models.Logging;
using KaleidoSavingPlan.Core.Helpers;

namespace KaleidoSavingPlan.Core.Integrations.SMTP.Implementations
{
    public class SimpleSmtp : ISimpleSmtp
    {
        private readonly int smtpPort = int.Parse(Environment.GetEnvironmentVariable("SMTP_PORT") ?? string.Empty);
        private readonly string? smtpServer = Environment.GetEnvironmentVariable("SMTP_SERVER");
        private readonly string? smtpUsername = Environment.GetEnvironmentVariable("SMTP_USERNAME");
        private readonly string? smtpPassword = Environment.GetEnvironmentVariable("CUSTOMCONNSTR_SMTP_PASSWORD");
        private readonly string? recipients = Environment.GetEnvironmentVariable("SMTP_RECIPIENTS");

        public async Task SendEmailNotificationAsync(EmailNotification notification)
        {
            if (SmtpIsMissConfigured()) return;

            string templatePath = Path.Combine(AppContext.BaseDirectory, "Assets/EmailTemplate.html");
            string htmlContent = await File.ReadAllTextAsync(templatePath);


            string status = notification.InformationalLevel.ToString();
            string subTitle = string.Format(notification.InformationalLevel.GetDescription(), notification.EventDetails);
            notification.Subject = $"{status}: {notification.Subject}";

            htmlContent = htmlContent
                .Replace("ReplaceMe_Title", notification.AppName)
                .Replace("ReplaceMe_Subtitle", subTitle)
                .Replace("ReplaceMe_MessageFrom", notification.Sender)
                .Replace("ReplaceMe_Body", notification.Message);

            MailMessage message = new()
            {
                BodyEncoding = Encoding.UTF8,
                Subject = notification.Subject,
                Body = htmlContent,
                IsBodyHtml = true,
                From = new MailAddress(smtpUsername!),
            };

            foreach (string recipient in recipients!.Split(";"))
            {
                message.To.Add(recipient.Trim());
            }

            SmtpClient client = new(smtpServer, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                EnableSsl = true,
                Port = smtpPort,
                Host = smtpServer!,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            await client.SendMailAsync(message);
        }


        private bool SmtpIsMissConfigured() =>
            smtpPort == 0 ||
            string.IsNullOrEmpty(smtpServer) ||
            string.IsNullOrEmpty(smtpUsername) ||
            string.IsNullOrEmpty(smtpPassword) || 
            string.IsNullOrEmpty(recipients);

    }
}
