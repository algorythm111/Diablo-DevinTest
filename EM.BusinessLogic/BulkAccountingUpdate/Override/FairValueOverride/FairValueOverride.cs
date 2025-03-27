using System;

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
        public string GrantType { get; set; }
    }
}
