using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum SeedCapitalSecurityIssueStatus
    {
        [Description("Pending")]
        Pending,
        [Description("Active")]
        Active,
        [Description("Converted")]
        Converted,
        [Description("CashRepayment")]
        CashRepayment,
        [Description("Deleted")]
        Deleted
    }
}
