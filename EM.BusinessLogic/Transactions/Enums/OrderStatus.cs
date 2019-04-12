using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum OrderStatus
    {
        Pending,
        Cancelled,
        [Description("Errored Out")]
        ErroredOut,
        Filled,
        [Description("Partial Fill")]
        PartialFill,
        Busted,
        [Description("Pending Cancellation")]
        PendingCancellation
    }
}
