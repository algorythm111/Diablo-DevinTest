using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Awards
{
    public abstract class ProfitInterest : RestrictedAward, IProfitInterest
    {
        public decimal GrantPrice { get; set; }
        public ProfitInterestVestingType VestingType => ProfitInterestVestingType.TimeBased;
        public ProfitInterestDistributionType DistributionMethod { get; set; }
    }
}
