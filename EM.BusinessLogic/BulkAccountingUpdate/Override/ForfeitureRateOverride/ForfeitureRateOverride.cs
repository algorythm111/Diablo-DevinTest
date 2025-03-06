using System;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride
{
    public class ForfeitureRateOverride : BaseBulkAccountingOverride
    {
        public long? ForfeitureRateId { get; set; }
        public decimal? ForfeiturePercentage { get; set; }
        public DateTime? VestingDate { get; set; }
        public short? MetricNumber { get; set; }
        public string AwardType { get; set; }

    }
}
