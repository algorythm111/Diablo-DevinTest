using System;
using EM.DTO.Securities;
using System.Collections.Generic;

namespace EM.DTO.ESPP
{
    public class ESPPVolatilityRateDTO
    {
        public int Id { get; set; }
        public int VolatilityRateId { get; set; }
        public DateTime VolatilityDate { get; set; }
        public SecurityDTO Security { get; set; }
        public decimal VolatilityRate { get; set; }
        public decimal ExpectedLife { get; set; }
        public string AllExpectedLife { get; set; }
        public decimal SampleExpectedLife { get; set; }
        public DateTime BeginDate { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
        public ESPPOfferingPeriodDTO EsppOfferingPeriod { get; set; }
        public ESPPPurchasePeriodDTO EsppPurchasePeriod { get; set; }
        public ESPPPlanDTO EsppPlan { get; set; }
        public string EsppPlanName { get; set; }
        public string EsppOfferingPeriodName { get; set; }
        public string EsppPurchasePeriodName { get; set; }
        public decimal OfferingPeriodId { get; set; }
        public decimal PurchasePeriodId { get; set; }
        public decimal EsppPlanId { get; set; }
        public decimal SecurityId { get; set; }
        public string StrCombine { get; set; }
    }
}
