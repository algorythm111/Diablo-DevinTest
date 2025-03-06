using System;


namespace EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride
{
    /// <summary>
    /// This class represent all data-points for forfeiture Rate override
    /// </summary>
    public class forfeitureRateOverrideDTO : BaseBulkAccountingOverrideDTO
    {
        public long? ForfeitureRateId { get; set; }
        public decimal? ForfeiturePercentage { get; set; }
        public DateTime? VestingDate { get; set; }
        public short? MetricNumber { get; set; }
        public string AwardType { get; set; }
    }
}
