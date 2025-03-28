
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;
using System;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride
{
    /// <summary>
    /// This class represent all data-points for fair value override Add business logic.
    /// </summary>
    public class FairValueOverrideAdd 
    {
        public DateTime? AsOfDate { get; set; }
        public long? OverrideId { get; set; }
        public long? OptionId { get; set; }
        public long? AwardId { get; set; }
        public float? FairValue { get; set; }
        public DateTime? VestDate { get; set; }
        public short? MetricNumber { get; set; }
        public float? PurchasePrice { get; set; }
        public float? MarketPrice { get; set; }
        public float? VolatilityRate { get; set; }
        public float? ExpectedTerm { get; set; }
        public float? RiskFreeInterestRate { get; set; }
        public float? DividendYield { get; set; }
        public AccountingStandard? AccountingStandard { get; set; }
    }
}
