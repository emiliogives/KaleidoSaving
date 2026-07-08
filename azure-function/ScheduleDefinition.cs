namespace KaleidoSavingPlan
{
    public static class ScheduleDefinition
    {
        public const int MaxRetryCount = 4;
        public const string RetryInterval = "00:15:00";

        // UTC +0 cron expression
        public const string StartSchedule = "0 0 0 * * *"; // 12am UTC
        public const string StopSchedule = "*/30 * * * * *"; // 6am UTC

        public static readonly string[] SkipNodeNames = [];// Nodes excluded from saving plan
    }
}
