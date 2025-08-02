using Microsoft.Azure.Functions.Worker;
using KaleidoSavingPlan.Core.Services;
using KaleidoSavingPlan.Core.Models.Logging;

namespace KaleidoSavingPlan.Functions
{
    public class StopInstances(
        IKaleidoNodeService kaleidoNodes,
        INotificationService notifications)
    {
        private readonly IKaleidoNodeService _kaleidoNodes = kaleidoNodes;
        private readonly INotificationService _notifications = notifications;


        [Function(nameof(StopInstances))]
        [FixedDelayRetry(ScheduleDefinition.MaxRetryCount, ScheduleDefinition.RetryInterval)]
        public async Task Run([TimerTrigger(ScheduleDefinition.StopSchedule)] TimerInfo timer)
        {
            try
            {
                if(await _kaleidoNodes.StartSavingPlanAsync(ScheduleDefinition.SkipNodeNames))
                {
                    string message =$"All instances have been stopped, saving plan started. Next run: {timer.ScheduleStatus?.Next: yyyy-MM-dd HH:MM}";
                    await _notifications.SendNotificationAsync<StopInstances>(message, LogLevel.Information);
                }
                else
                {
                    throw new Exception("Failed to start saving plan.");
                }
            }
            catch (Exception ex)
            {
                string message = $"An error occurred while stopping instances: {ex.Message}. Next run in {ScheduleDefinition.RetryInterval}";
                await _notifications.SendNotificationAsync<StopInstances>(message, LogLevel.Error, ex.Source);

                throw;
            }
            
        }
    }
}
