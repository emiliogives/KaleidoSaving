
using KaleidoSavingPlan.Integrations.Kaleido;
using KaleidoSavingPlan.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using KaleidoSavingPlan.Services;
using System.Text.Json;

namespace KaleidoSavingPlan.Functions
{
    public class FunctionalTesting(
        INodesInfo nodesInfo,
        IPowerStateController powerState,
        INotificationService notifications)
    {
        private readonly INodesInfo _nodesInfo = nodesInfo;
        private readonly IPowerStateController _powerState = powerState;
        private readonly INotificationService _notifications = notifications;



        [Function("FunctionalTesting")]
        [FixedDelayRetry(Constants.MaxRetryCount, "00:00:30")]
        public async Task Run([TimerTrigger("0 13 19 * * *")] TimerInfo myTimer)
        {
            try
            {
                throw new Exception("This is a test exception");
                var items = await GetRunningInstances();
                string serializedContent = JsonSerializer.Serialize(items);

                await _notifications.SendNotificationAsync<FunctionalTesting>(serializedContent, LogLevel.Information);
            }
            catch (Exception ex)
            {
                string message = $"An error occurred while starting instances: {ex.Message}. Next run in 30segs";

                await _notifications.SendNotificationAsync<FunctionalTesting>(message, LogLevel.Error);

                throw;
            }

        }

        private async Task<List<NodeMetadata>> GetRunningInstances()
        {
            List<ConsortiaEnvironment> environments = [];
            List<NodeMetadata> nodes = [];

            var consortias = await _nodesInfo.GetConsortiasAsync();

            foreach (var consortia in consortias)
            {
                var environment = await _nodesInfo.GetEnvironmentsAsync(consortia.Id);
                if (environment is null) continue;

                environments.AddRange(environment);
            }

            foreach (var environment in environments)
            {
                var environmentNodes = await _nodesInfo.GetNodesAsync(environment);
                if (environmentNodes is null) continue;

                var filteredNodes = environmentNodes
                    .Where(e => !Constants.SkipNodeNames.Contains(e.Name));

                nodes.AddRange(filteredNodes);
            }

            return nodes;

        }

    }
}
