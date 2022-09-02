using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPEquityholderPayPeriod
    {
        [Description("Weekly")] Weekly,
        [Description("Bi-Weekly")] BiWeekly,
        [Description("Monthly")] Monthly,
        [Description("Semi-Monthly")] SemiMonthly
    }
}
