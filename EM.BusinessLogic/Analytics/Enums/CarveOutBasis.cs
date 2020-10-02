using System.ComponentModel;

namespace EM.BusinessLogic.Analytics.Enums
{
    public enum CarveOutBasis
    {
        [Description("Fixed Amount ($)")]
        FixedAmount,

        [Description("Fixed Rate (%)")]
        FixedRate,

        [Description("Variable Amount ($)")]
        VariableAmount,

        [Description("Variable Rates ($)")]
        VariableRates
    }
}
