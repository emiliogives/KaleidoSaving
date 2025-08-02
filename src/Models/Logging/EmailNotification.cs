using System.Reflection;

namespace KaleidoSavingPlan.Core.Models.Logging
{
    public class EmailNotification
    {
        public string Subject { get; set; } = string.Empty;
        public string AppName { get; set; } = Assembly.GetEntryAssembly()?.GetName().Name ?? string.Empty;
        public string Sender { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string EventDetails { get; set; } = string.Empty;
        public LogLevel InformationalLevel { get; set; }
    }
}
