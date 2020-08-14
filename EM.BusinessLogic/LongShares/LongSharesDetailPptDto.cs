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
        public int? offeringPeriodId { get; set; }
        public int? grantId { get; set; }
        public int? awardId { get; set; }
        public int? exerciseId { get; set; }
        public DateTime? availableSaleDate { get; set; }

        public decimal sharesBlocked { get; set; }
        public decimal estimatedGain { get; set; }
        public decimal estimatedProceeds { get; set; }
        public string status { get; set; }
        public decimal sharesPending { get; set; }
    }
}
