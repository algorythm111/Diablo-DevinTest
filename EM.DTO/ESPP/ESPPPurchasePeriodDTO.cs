using System;

namespace EM.DTO.ESPP
{
    public class ESPPPurchasePeriodDTO
    {
        public int Id { get; set; }
        public int PurchasePeriodId { get; set; }
        public int? PurchasePeriodNum { get; set; }
        public int OfferingPeriodId { get; set; }
        public int PlanId { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? FMVAtBeginning { get; set; }
        public decimal? PurchaseDateFMV { get; set; }
        public decimal? CompanyShareLimit { get; set; }
        public decimal? PurchaseShareLimit { get; set; }
        public decimal? FairMarketValueAtGrant { get; set; }
        public decimal? SharesPurchased { get; set; }
        public decimal? PurchaseTotal { get; set; }
        public decimal? PurchasePrice { get; set; }
        public string PlanName { get; set; }
        public string OfferingPeriodRange { get; set; }
        public DateTime? ResetDate { get; set; }
        public string ResetToOPNumber { get; set; }
        public string PlanSecurityCurrency { get; set; }
    }
}
