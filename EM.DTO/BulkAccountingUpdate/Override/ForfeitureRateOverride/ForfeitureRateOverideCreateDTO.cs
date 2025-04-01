using System;

namespace EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride
{
    /// <summary>
    /// This class represent all data-points for forfeiture Rate override to create
    /// </summary>

    public class ForfeitureRateOverideCreateDTO: BaseBulkAccountingOverrideDTO
    {
        public decimal? ForfeiturePercentage { get; set; }
        public DateTime? VestingDate { get; set; }

    }
}
