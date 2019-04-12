using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum AccrualDaysType
    {
        [Description("360")]
        ThreeSixty = 1,
        [Description("365")]
        ThreeSixtyFive = 2,
        [Description(null)]
        Unknown = 0
    }
}