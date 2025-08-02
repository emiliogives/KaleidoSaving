using KaleidoSavingPlan.Core.Integrations.Kaleido.Shared;
using KaleidoSavingPlan.Core.Models.KaleidoAPI;
using System.Text;
using System.Text.Json;

namespace KaleidoSavingPlan.Core.Integrations.Kaleido.Implementations
{
    public class NodesInfo(IClient client) : INodesInfo
    {
        private readonly IClient _client = client;

        public async Task<List<Consortia>> GetConsortiasAsync()
        {
            string path = "/consortia";
            var consortias = await GetContentAsync<List<Consortia>>(path);
            
            return consortias;
        }

        public async Task<List<ConsortiaEnvironment>> GetEnvironmentsAsync(string consortiaId)
        {
            string path = $"/consortia/{consortiaId}/environments";
            var environments = await GetContentAsync<List<ConsortiaEnvironment>>(path);

            return environments;
        }

        public async Task<List<NodeMetadata>> GetNodesAsync(ConsortiaEnvironment environment)
        {
            string path = $"/consortia/{environment.ConsortiaId}/environments/{environment.Id}/nodes";
            var nodes = await GetContentAsync<List<NodeMetadata>>(path);

            foreach (var node in nodes) 
            { 
                node.Environment = environment;
            }

            return nodes;
        }

        private async Task<T> GetContentAsync<T>(string path)
        {
            var req = HttpRequest.CreateRequestMessage(path, HttpMethod.Get);
            var response = await _client.SendRequestAsync(req) ?? 
                throw new Exception($"Response is null {path} | {nameof(T)}");

            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode) 
                throw new Exception($"{path} | {nameof(T)} | Error: {content}");

            return JsonSerializer.Deserialize<T>(content) ?? 
                throw new Exception($"Deserialization failed {path} | {nameof(T)}");
        }
    }
}
