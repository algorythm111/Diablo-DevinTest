using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum FractionalPayoutMethodType
    {
        [Description("Cash Payout")]
        CashPayout = 1,
        [Description(null)]
        Unknown = 0
    }
}