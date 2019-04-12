using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum DividendsAccrualFrequencyType
    {
        [Description("Annually")]
        Annually = 1,
        [Description("Daily")]
        Daily = 5,
        [Description("Monthly")]
        Monthly = 4,
        /// <summary>Default</summary>
        [Description("NA")]
        NA = 0,
        [Description("Quarterly")]
        Quarterly = 3,
        [Description("Semiannually")]
        SemiAnnually = 2
    }
}