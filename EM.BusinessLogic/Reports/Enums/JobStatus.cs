using System.ComponentModel;

namespace EM.BusinessLogic.Reports.Enums
{
    public enum JobStatus
    {
        [Description("P")]
        Pending = 0,
        [Description("R")]
        Running = 1,
        [Description("C, CE, F")]
        CompletedAll = 2,
        [Description("F, CE")]
        CompletedErrors = 3,
        [Description("C")]
        CompletedNoerrors = 4,
        [Description("N")]
        NoDataFound = 5,
        [Description("C0")]
        InitRunning = 6,
        Today = 7,
        ThisWeek = 8        
    }
}
