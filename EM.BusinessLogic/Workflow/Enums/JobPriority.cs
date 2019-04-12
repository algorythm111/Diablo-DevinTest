using System.ComponentModel;

namespace EM.BusinessLogic.Workflow.Enums
{
    public enum JobPriority
    {
        [Description("Run immediately")]
        Immediate = 1,
        [Description("Run ASAP")]
        ASAP = 2,
        [Description("Run with normal priority and is the dafault for job queue")]
        Normal = 3,
        [Description("Run with low priority for rpts submitted from Batch Console")]
        LowForBRSReports = 5,
        [Description("Run with low priority")]
        Low = 4,
        [Description("Run with lowest priority")]
        Lowest = 9
    }
}
