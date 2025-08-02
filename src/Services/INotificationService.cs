using KaleidoSavingPlan.Core.Models.Logging;

namespace KaleidoSavingPlan.Core.Services
{
    public interface INotificationService
    {
        Task SendNotificationAsync<T>(string message, LogLevel loglevel, string? eventDetails = null);
    }
}
