using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum TranchesProRate
    {
        [Description("OnlyOutstanding")]
        OnlyOutstanding,

        [Description("OnlyNextVestingDate")]
        OnlyNextVestingDate,

        [Description("Current")]
        Current,
        
        [Description("FutureUnvested")]
        Future,
        
        [Description("GrantLevelAll")]
        All,
    }
}
