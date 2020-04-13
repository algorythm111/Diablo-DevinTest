using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Awards
{
    public interface IPerformanceProfitInterest : IPerformanceAward
    {
        decimal GrantPrice { get; set; }
        ProfitInterestVestingType VestingType { get; }
    }
}
