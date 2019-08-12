using System.ComponentModel;

namespace EM.BusinessLogic.Awards.Enums
{
    public enum DividendEquivalentType
    {
        [Description("N/A")]
        NA,
        [Description("Either Cash Or Stock")]
        EitherCashOrStock,
        Cash,
        Stock,
        [Description("Cash Accrued")]
        CashAccrued
    }
}
