using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum IssueStatus
    {
        [Description("Active")]
        Active,
        [Description("Cancelled")]
        Cancelled,
        [Description("Transferred")]
        Transferred,
        [Description("Repurchased")]
        Repurchased,
        [Description("Split")]
        Split
    }
}
