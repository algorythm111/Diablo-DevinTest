using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPPlanAccounting
    {
        [Description("Graded Amortization")]
        GradedAmort,
        [Description("Pure Straight-Line Amortization")]
        PureStraightLine,
        [Description("Modified Straight-Line Amortization")]
        ModifiedStraightLine
    }

}
