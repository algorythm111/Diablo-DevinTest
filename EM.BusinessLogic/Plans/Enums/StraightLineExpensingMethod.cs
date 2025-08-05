using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum StraightLineExpensingMethod
    {
        [Description("")]
        Blank,
        [Description("Greater Of Pure Or ModifiedSL")]
        GreaterOfPureOrModifiedSL,
        [Description("ISO/NQ Split Awards Use ModifiedSL")]
        ISONQSplitAwardsUseModifiedSL,
        [Description("All Awards Use Modified Straight Line")]
        AllAwardsUseModifiedStraightLine
    }
}
