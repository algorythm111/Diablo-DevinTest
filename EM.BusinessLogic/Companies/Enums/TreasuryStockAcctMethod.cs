using System.ComponentModel;

namespace EM.BusinessLogic.Companies.Enums
{
    public enum TreasuryStockAcctMethod
    {
        [Description("Cost")]
        Cost,
        [Description("Par Value")]
        ParValue,
        [Description("Constructive Retirement")]
        ConstructiveRetirement
    }
}
