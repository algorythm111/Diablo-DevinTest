using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum OrderActionType
    {
        Market,
        [Description("Good Until Cancel")]
        GoodTillCancelled,
        [Description("Day Limit")]
        DayLimit,
        [Description("Non-Market Sale")]
        NonMarketSale,
        None
    }
}
