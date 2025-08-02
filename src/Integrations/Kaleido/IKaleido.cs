using KaleidoSavingPlan.Core.Models.KaleidoAPI;

namespace KaleidoSavingPlan.Core.Integrations.Kaleido
{
    public interface IClient
    {
        Task<HttpResponseMessage?> SendRequestAsync(HttpRequestMessage request);
    }

    public interface INodesInfo
    {
        Task<List<Consortia>> GetConsortiasAsync();
        Task<List<ConsortiaEnvironment>> GetEnvironmentsAsync(string consortiaId);
        Task<List<NodeMetadata>> GetNodesAsync(ConsortiaEnvironment environment);
    }

    public interface IPowerStateController
    {
        Task<bool> SuspendAllNodesAsync(List<NodeMetadata> nodes);
        Task<bool> SuspendNodeAsync(NodeMetadata node);

        Task<bool> WakeUpAllNodesAsync(List<NodeMetadata> nodes);
        Task<bool> WakeUpNodeAsync(NodeMetadata node);
    }

}
