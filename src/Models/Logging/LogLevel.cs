using System.ComponentModel;

namespace KaleidoSavingPlan.Core.Models.Logging
{
    public enum LogLevel
    {
        [Description("{0}")]
        Information = 0,
        [Description("Something unexpected happened with the Kaleido service. {0}")]
        Warning = 1,
        [Description("Something didn't work as expected with the Kaleido service. {0}")]
        Error = 2,
        [Description("{0} - The action was successfully completed.")]
        Success = 3,
    }
}
