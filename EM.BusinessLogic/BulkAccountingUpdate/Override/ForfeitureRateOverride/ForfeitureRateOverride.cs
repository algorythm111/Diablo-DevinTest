using System;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride
{
    /// <summary>
    /// This class represent all data-points for forfeitureRate override
    /// </summary>
    public class ForfeitureRateOverride : BaseBulkAccountingOverride
    {
        public long? ForfeitureRateId { get; set; }
        public decimal? ForfeiturePercentage { get; set; }
        public DateTime? VestingDate { get; set; }
        public string PerformanceCycle { get; set; }
        public short? MetricNumber { get; set; }
        public string MetricName { get; set; }
    }
}
