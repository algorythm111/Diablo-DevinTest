using System;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride
{
    /// <summary>
    /// This class represent all data-points for forfeitureRate override to update
    /// </summary>
    public class ForfeitureRateOverrideUpdate
    {
        public long? ForfeitureRateId { get; set; }
        public DateTime? AsOfDate { get; set; }
        public decimal? ForfeiturePercentage { get; set; }
        public DateTime? VestingDate { get; set; }
        public long? OptionId { get; set; }
        public long? AwardId { get; set; }
        public bool IsPerformanceHybridModel { get; set; }

    }
}
