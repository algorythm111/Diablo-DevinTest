using System.ComponentModel;

namespace EM.BusinessLogic.Connectors.Enums
{
    public enum TransferStatus
    {
        [Description("Not Available")]
        Undefined,
        Successful,
        Pending,
        Failed,
        [Description("In Progress")]
        InProgress,
        Waiting,
        [Description("Completed With Errors")]
        CompletedWithErrors
    }
}
