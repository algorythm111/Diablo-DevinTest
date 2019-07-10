using System;

namespace EM.DTO.ESPP
{
    public class ESPPPurchasePeriodShallowDTO
    {
        public DateTime? BeginDate { get; set; }
        public int? CompanyShareLimit { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? FairMarketValueAtGrant { get; set; }
        public decimal? FmvAtBeginning { get; set; }
        public int Id { get; set; }
        public int? OfferingPeriodId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public int? PurchasePeriodNumber { get; set; }
        public int? PurchaseShareLimit { get; set; }
        public DateTime? ResetDate { get; set; }
        public DateTime? SettlementDate { get; set; }
    }
}
