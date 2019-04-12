using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum JobStatus
    {
        Pending,
        [Description("Completed Successfully")]
        CompletedSuccessfully,
        [Description("Completed With Errors")]
        CompletedWithErrors,
        Running,
        Unknown
    }
}
