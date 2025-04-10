using System;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;


namespace EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride
{
    /// <summary>
    /// This class represent all data-points for forfeiture Rate override to update
    /// </summary>
    public class ForfeitureRateOverrideUpdateDTO
    {
        public long? ForfeitureRateId { get; set; }
        public decimal? ForfeiturePercentage { get; set; }

    }
}
