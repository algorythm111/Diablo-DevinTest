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
    public static class EsppEquityHolderPayPeriodExtensions
    {
        public static bool TryGetPayPeriodsPerYear(this ESPPEquityholderPayPeriod payPeriod, out decimal payPeriodsPerYear)
        {
            payPeriodsPerYear = 0;
            switch (payPeriod)
            {
                case ESPPEquityholderPayPeriod.BiWeekly:
                    payPeriodsPerYear = 26m;
                    return true;
                case ESPPEquityholderPayPeriod.Monthly:
                    payPeriodsPerYear = 12m;
                    return true;
                case ESPPEquityholderPayPeriod.SemiMonthly:
                    payPeriodsPerYear = 24m;
                    return true;
                case ESPPEquityholderPayPeriod.Weekly:
                    payPeriodsPerYear = 52m;
                    return true;
                default:
                    return false;
            }
        }
    }
}
