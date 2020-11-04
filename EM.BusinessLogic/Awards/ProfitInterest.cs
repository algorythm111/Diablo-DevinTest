using System.ComponentModel.DataAnnotations;
using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Awards
{
    public abstract class ProfitInterest : RestrictedAward, IProfitInterest
    {
        public decimal? GrantPrice { get; set; }
        public PiuVestingType PiuVestingType => PiuVestingType.TimeBased;
        public PiuDistributionMethod PiuDistributionMethod { get; set; }
        public bool PiuReq100PctVesting { get; set; }
        public decimal? ExitVestTriggerMultiple { get; set; }
        public decimal? PiuSharesRepurchased { get; set; }
    }
}
