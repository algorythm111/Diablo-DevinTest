using EM.BusinessLogic.Plans.Enums;
using System;

namespace EM.BusinessLogic.Awards
{
    public abstract class PerformanceProfitInterest : PerformanceRestrictedAward, IProfitInterest, IPerformanceProfitInterest
    {
        public decimal? GrantPrice { get; set; }
        public PiuVestingType PiuVestingType => PiuVestingType.PerformanceBased;
        public PiuDistributionMethod PiuDistributionMethod { get; set; }
        public bool PiuReq100PctVesting { get; set; }
        public DateTime? PiuPerformanceTrueUpProcessedDate { get; set; }
        public decimal? ExitVestTriggerMultiple { get; set; }
        public decimal? PiuSharesRepurchased { get; set; }
    }
}
