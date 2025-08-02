using Microsoft.Azure.Functions.Worker;
using KaleidoSavingPlan.Core.Services;
using KaleidoSavingPlan.Core.Models.Logging;

namespace KaleidoSavingPlan.Functions
{
    public class StartInstances(
        IKaleidoNodeService kaleidoNodes,
        INotificationService notifications)
    {
        private readonly IKaleidoNodeService _kaleidoNodes = kaleidoNodes;
        private readonly INotificationService _notifications = notifications;


        [Function(nameof(StartInstances))]
        [FixedDelayRetry(ScheduleDefinition.MaxRetryCount, ScheduleDefinition.RetryInterval)]
        public async Task Run([TimerTrigger(ScheduleDefinition.StartSchedule)] TimerInfo timer)
        {
            try
            {
                if(await _kaleidoNodes.StopSavingPlanAsync(ScheduleDefinition.SkipNodeNames))
                {
                    string message = $"All instances have been started, saving plan stopped. Next run: {timer.ScheduleStatus?.Next: yyyy-MM-dd HH:MM}";
                    await _notifications.SendNotificationAsync<StartInstances>(message, LogLevel.Success);
                }
                else
                {
                    throw new Exception("Failed to start saving plan.");
                }
            }
            catch (Exception ex)
            {
                string message = $"An error occurred while starting instances: {ex.Message}. Next run in {ScheduleDefinition.RetryInterval}";
                await _notifications.SendNotificationAsync<StartInstances>(message, LogLevel.Error, ex.Source);

                throw;
            }
            
        }
    }
}
