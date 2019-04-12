using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum CommissionBasis
    {
        [Description("Per Share")]
        PerShare,
        [Description("Per $1.00 of Sale Amount")]
        PerOneDollarOfSaleAmount
    }
}
