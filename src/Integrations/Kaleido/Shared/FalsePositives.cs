namespace KaleidoSavingPlan.Core.Integrations.Kaleido.Shared
{
    internal static class FalsePositives
    {
        public static readonly List<string> Cases =
        [
            "Cannot stop node which is not in started state", // Already stopped
            "Cannot start node which is not in stopped state", // Already running
        ];
    }
}
