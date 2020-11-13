using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum DividendsPaidIn
    {
        [Description("")]
        Unspecified,

        [Description("Cash")]
        Cash,

        [Description("Stock")]
        Stock,
    }
}
