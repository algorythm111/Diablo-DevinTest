using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPPlanAccounting
    {
        [Description("Graded Amortization")]
        GradedAmort,        
        [Description("Modified Straight-Line Amortization")]
        ModifiedStraightLine,
        [Description("Pure Straight-Line Amortization")]
        PureStraightLine
    }

}
