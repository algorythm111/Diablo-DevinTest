using System;

namespace EM.BusinessLogic.Transactions
{
    public class AwardTempTaxableEvent
    {
        public int? RsTaxableEventId { get; set; }
        public int? RsAwardId { get; set; }
        public int? RsuDeferralId { get; set; }
        public DateTime? EventDate { get; set; }
        public string RsTaxEventTypeCode { get; set; }
        public int? SharesTaxed { get; set; }
        public int? MarketPriceAtTaxableEvent { get; set; }
        public int? SharesWithHeldForTaxes { get; set; }
        public int? SecurityIssueId { get; set; }
        public int? DeSharesTaxed { get; set; }
    }
}