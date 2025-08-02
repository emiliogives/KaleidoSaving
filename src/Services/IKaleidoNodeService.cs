namespace KaleidoSavingPlan.Core.Services
{
    public interface IKaleidoNodeService
    {
        Task<bool> StopSavingPlanAsync(string[]? skippingNodes = null);
        Task<bool> StartSavingPlanAsync(string[]? skippingNodes = null);
    }
}
