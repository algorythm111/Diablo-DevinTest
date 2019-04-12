using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum InterestCalculationFrequencyType
    {
        [Description("Annually")]
        Annually = 4,
        [Description("Monthly")]
        Monthly = 1,
        [Description("Quarterly")]
        Quarterly = 2,
        [Description("Semi-Annually")]
        SemiAnnually = 3,
        [Description(null)]
        Unknown = 0
    }
}