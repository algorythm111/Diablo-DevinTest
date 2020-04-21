
using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Awards
{
    public interface IProfitInterest: IRestrictedAward
    {
        decimal GrantPrice { get; set; }
        ProfitInterestVestingType VestingType { get; }
        ProfitInterestDistributionType DistributionMethod { get; set; }
    }
}
