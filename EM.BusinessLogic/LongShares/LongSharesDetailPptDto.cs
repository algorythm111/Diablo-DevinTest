using System;

namespace EM.BusinessLogic.LongShares
{
    public class LongSharesDetailPptDto
    {
        public int lotid { get; set; }
        public DateTime? lotdate { get; set; }
        public string sourceevent { get; set; }
        public string sourceid { get; set; }
        public decimal costbasis { get; set; }
        public decimal transferInPartner { get; set; }
        public decimal transferOutPartner { get; set; }
        public decimal numberofshares { get; set; }
        public decimal availableshares { get; set; }
        public decimal sharesSoldOrTransfered { get; set; }
        public decimal? offeringPeriodId { get; set; }
        public decimal? grantId { get; set; }
        public decimal? awardId { get; set; }
        public decimal? exerciseId { get; set; }

        public decimal sharesBlockedFromSale { get; set; }
        public decimal estimatedGain { get; set; }
        public decimal estimatedProceeds { get; set; }
        public string status { get; set; }
    }
}
