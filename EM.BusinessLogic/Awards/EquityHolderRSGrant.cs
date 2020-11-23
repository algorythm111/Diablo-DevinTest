using System;

namespace EM.BusinessLogic.Awards
{
    public class EquityHolderRSGrant
    {
        public string AwardNumber { get; set; }
        public DateTime? AwardDate { get; set; }
        public string Type { get; set; }
        public decimal? AwardDateFMV { get; set; }
        public decimal? SharesAwarded { get; set; }
        public decimal? SharesVested { get; set; }
        public decimal? SharesUnvested { get; set; }
        public decimal? SharesCancelled { get; set; }
    }
}
