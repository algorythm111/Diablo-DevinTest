using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum TranchesProRate
    {
        [Description("OnlyOutstanding")]
        OnlyOutstanding,

        [Description("OnlyNextVestingDate")]
        OnlyNextVestingDate,

        [Description("Current Tranche")]
        Current,
        
        [Description("Future Tranche")]
        Future,
        
        [Description("All Tranche")]
        All,
    }
}
