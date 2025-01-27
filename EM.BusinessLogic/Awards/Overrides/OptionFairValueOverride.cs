using System;

namespace EM.BusinessLogic.Awards.Overrides
{
    public class OptionFairValueOverride : BaseOverride
    {
        public int Id { get; set; }
        public decimal? VolatilityRate { get; set; }
        public decimal? MarketPriceAtGrant { get; set; }
        public decimal? DividendRate { get; set; }
        public decimal? FairValue { get; set; }
        public decimal? PricingTerm { get; set; }
        public decimal? RiskFreeInterestRate { get; set; }
        public DateTime? TrancheEndDate { get; set; }
        public string AccountingStandard { get; set; }
        public decimal? Metric { get; set; }

    }
}
