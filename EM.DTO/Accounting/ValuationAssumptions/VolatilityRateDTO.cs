using System;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class VolatilityRateDTO
    {
        public int Id { get; set; }
        public DateTime EffectiveDate { get; set; }
        public bool AllExpectedTerms { get; set; }
        public decimal? ExpectedTerm { get; set; }
        public decimal Rate { get; set; }
        public decimal? StatisticalVolatilityRate { get; set; }
        public decimal SecurityId { get; set; }
        public string SecurityName { get; set; }
        public string AccountingStandard { get; set; }
    }
}
