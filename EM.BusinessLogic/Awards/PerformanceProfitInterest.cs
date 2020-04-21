using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Awards
{
    public abstract class PerformanceProfitInterest : PerformanceRestrictedAward, IProfitInterest, IPerformanceProfitInterest
    {
        public decimal GrantPrice { get; set; }
        public PiuVestingType VestingType => PiuVestingType.PerformanceBased;
        public PiuDistributionMethod DistributionMethod { get; set; }
    }
}
