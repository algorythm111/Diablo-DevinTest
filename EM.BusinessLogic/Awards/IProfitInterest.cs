using EM.BusinessLogic.Plans.Enums;


namespace EM.BusinessLogic.Awards
{
    public interface IProfitInterest: IRestrictedAward
    {
        decimal? GrantPrice { get; set; }
        PiuVestingType PiuVestingType { get; }
        PiuDistributionMethod PiuDistributionMethod { get; set; }
        bool PiuReq100PctVesting { get; set; }
        decimal? ExitVestTriggerMultiple { get; set; }
        decimal? PiuSharesRepurchased { get; set; }
    }
}
