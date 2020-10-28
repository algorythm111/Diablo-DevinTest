using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum DividendPayout
    {
        [Description("Interest Accrues")]
        InterestAccrues, // default

        [Description("Interest Paid")]
        InterestPaid,
    }
}
