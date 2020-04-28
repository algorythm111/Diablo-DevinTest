using EM.BusinessLogic.Plans.Enums;


namespace EM.BusinessLogic.Awards
{
    public interface IProfitInterest: IRestrictedAward
    {
        decimal? GrantPrice { get; set; }
        PiuVestingType PiuVestingType { get; set; }
        PiuDistributionMethod PiuDistributionMethod { get; set; }
        public bool PiuReq100PctVesting { get; set; } 
    }
}
