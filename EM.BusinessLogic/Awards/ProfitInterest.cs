using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Awards
{
    public abstract class ProfitInterest : RestrictedAward, IProfitInterest
    {
        public decimal GrantPrice { get; set; }
        public PiuVestingType VestingType => PiuVestingType.TimeBased;
        public PiuDistributionMethod DistributionMethod { get; set; }
    }
}
