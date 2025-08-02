using KaleidoSavingPlan.Core.Models.KaleidoAPI;
using KaleidoSavingPlan.Core.Integrations.Kaleido.Shared;
using System.Text;
using System.Diagnostics.CodeAnalysis;

namespace KaleidoSavingPlan.Core.Integrations.Kaleido.Implementations
{
    public class PowerStateController(IClient client) : IPowerStateController
    {
        private const string SystemMonitorNodeName = "System Monitor";
        private readonly IClient _client = client;

        public async Task<bool> SuspendAllNodesAsync(List<NodeMetadata> nodes)
        {
            int successCount = 0;

            if(nodes.Any(e => e.Name == SystemMonitorNodeName)) 
                nodes.RemoveAll(e => e.Name == SystemMonitorNodeName);

            foreach (var node in nodes)
            {
                successCount += Convert.ToInt32(await SuspendNodeAsync(node));
            }

            return successCount == nodes.Count;
        }


        public async Task<bool> WakeUpAllNodesAsync(List<NodeMetadata> nodes)
        {
            int successCount = 0;

            if (nodes.Any(e => e.Name == SystemMonitorNodeName))
                nodes.RemoveAll(e => e.Name == SystemMonitorNodeName);

            foreach (var node in nodes)
            {
                successCount += Convert.ToInt32(await WakeUpNodeAsync(node));
            }

            return successCount == nodes.Count;
        }

        public async Task<bool> SuspendNodeAsync(NodeMetadata node)
        {
            //if(node.Name == SystemMonitorNodeName)
            //    return await PauseEnvironment(node.Environment!); // UPSERTCapabilityNotYetEnabled

            string path = $"/consortia/{node.Environment?.ConsortiaId}" +
                $"/environments/{node.EnvironmentId}" +
                $"/nodes/{node.Id}/stop";

            return await SendRequestAsync(path, HttpMethod.Post);
        }

        public async Task<bool> WakeUpNodeAsync(NodeMetadata node)
        {
            //if (node.Name == SystemMonitorNodeName)
            //    return await ResumeEnvironment(node.Environment!); // UPSERTCapabilityNotYetEnabled

            string path = $"/consortia/{node.Environment?.ConsortiaId}" +
                $"/environments/{node.EnvironmentId}" +
                $"/nodes/{node.Id}/start";

            return await SendRequestAsync(path, HttpMethod.Post);
        }

        [Experimental("UPSERTCapabilityNotYetEnabled")]
        private Task<bool> PauseEnvironment(ConsortiaEnvironment environment)
        {
            string path = $"/consortia/{environment.ConsortiaId}" +
                $"/environments/{environment.Id}";

            var requestObject  = new ConsortiaEnvironment
            {
                State = "pause"
            };

            return SendRequestAsync(path, HttpMethod.Put, requestObject);
        }


        [Experimental("UPSERTCapabilityNotYetEnabled")]
        private Task<bool> ResumeEnvironment(ConsortiaEnvironment environment)
        {
            string path = $"/consortia/{environment.ConsortiaId}" +
                $"/environments/{environment.Id}";

            var requestObject = new ConsortiaEnvironment
            {
                State = "live"
            };

            return SendRequestAsync(path, HttpMethod.Put, requestObject);
        }

        private async Task<bool> SendRequestAsync(string path, HttpMethod method, object? body = null)
        {
            var req = HttpRequest.CreateRequestMessage(path, method, body);
            req.Content = new StringContent("{}", Encoding.UTF8, "application/json");

            try
            {
                var response = await _client.SendRequestAsync(req) ?? throw new Exception($"Response is null {path}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                if (FalsePositives.Cases.Any(ex.Message.Contains))
                    return true;

                throw;
            }
        }
    }
}
