using System;


namespace EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride
{
    /// <summary>
    /// This class represent all data-points for forfeiture Rate override
    /// </summary>
    public class ForfeitureRateOverrideDTO : BaseBulkAccountingOverrideDTO
    {
        public long? ForfeitureRateId { get; set; }
        public decimal? ForfeiturePercentage { get; set; }
        public DateTime? VestingDate { get; set; }
        public string PerformanceCycle { get; set; }
        public string Metric { get; set; }
    }
}
