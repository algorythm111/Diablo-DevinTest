using System;

namespace EM.DTO.BulkAccountingUpdate.Override.FairValueOverride
{
    /// <summary>
    /// This class represent all data-points for fair value override.
    /// </summary>
    public class FairValueOverrideDTO : BaseBulkAccountingOverrideDTO
    {
        public long? OverrideId { get; set; }
        public float? FairValue { get; set; }
        public DateTime? VestDate { get; set; }
        public float? PurchasePrice { get; set; }
        public float? MarketPrice { get; set; }
        public float? VolatilityRate { get; set; }
        public float? ExpectedTerm { get; set; }
        public float? RiskFreeInterestRate { get; set; }
        public float? DividendYield { get; set; }
        public string AccountingStandard { get; set; }
        public string PerformanceCycle { get; set; }
        public string Metric { get; set; }

    }
}
