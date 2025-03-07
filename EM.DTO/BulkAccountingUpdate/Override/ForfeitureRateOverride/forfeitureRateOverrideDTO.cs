using System;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;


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
        public short? MetricNumber { get; set; }
    }
}
