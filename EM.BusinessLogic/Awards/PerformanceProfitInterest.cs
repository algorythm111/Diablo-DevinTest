using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Awards
{
    public abstract class PerformanceProfitInterest : PerformanceRestrictedAward, IProfitInterest, IPerformanceProfitInterest
    {
        public decimal GrantPrice { get; set; }
        public ProfitInterestVestingType VestingType => ProfitInterestVestingType.PerformanceBased;
        public ProfitInterestDistributionType DistributionType { get; set; }
    }
}
