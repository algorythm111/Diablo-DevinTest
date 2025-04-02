using System;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride
{
    /// <summary>
    /// This class represent all data-points for fair value override.
    /// </summary>
    public class FairValueOverride : BaseBulkAccountingOverride
    {
        public long? OverrideId { get; set; }
        public float? FairValue { get; set; }
        public DateTime? VestDate { get; set; }
        public short? MetricNumber { get; set; }
        public float? PurchasePrice { get; set; }
        public float? MarketPrice { get; set; }
        public float? VolatilityRate { get; set; }
        public float? ExpectedTerm { get; set; }
        public float? RiskFreeInterestRate { get; set; }
        public float? DividendYield { get; set; }
        public string AccountingStandardCode { get; set; }
        public AccountingStandard? AccountingStandard { get; set; }
    }
}
