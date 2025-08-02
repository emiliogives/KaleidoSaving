using KaleidoSavingPlan.Core.Integrations.Kaleido;
using KaleidoSavingPlan.Core.Models.KaleidoAPI;

namespace KaleidoSavingPlan.Core.Services.Implementations
{
    public class KaleidoNodeService(INodesInfo nodesInfo, IPowerStateController powerState): IKaleidoNodeService
    {
        private readonly INodesInfo _nodesInfo = nodesInfo;
        private readonly IPowerStateController _powerState = powerState;

        public async Task<bool> StartSavingPlanAsync(string[]? skippingNodes = null)
        {
            skippingNodes ??= [];
            var instances = await GetInstances(skippingNodes);

            return await _powerState.SuspendAllNodesAsync(instances);
        }

        public async Task<bool> StopSavingPlanAsync(string[]? skippingNodes = null)
        {
            skippingNodes ??= [];
            var instances = await GetInstances(skippingNodes);
            return await _powerState.WakeUpAllNodesAsync(instances);
        }


        private async Task<List<NodeMetadata>> GetInstances(string[] skippingNodes)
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
                    .Where(e => !skippingNodes.Contains(e.Name));

                nodes.AddRange(filteredNodes);
            }

            return nodes;

        }
    }
}
