using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum PerformanceOverrideAcctEffectiveDateType
    {
        [Description("")]
        None,
        [Description("Vesting Date")]
        VestingDate,
        [Description("Other")]
        Other
    }
}