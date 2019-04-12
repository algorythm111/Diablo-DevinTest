using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum OrderType
    {
        [Description("New Order")]
        NewOrder,
        Cancel,
        [Description("Price Change")]
        PriceChange
    }
}