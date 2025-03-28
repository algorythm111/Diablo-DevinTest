

using System;

namespace EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride
{
    public class ForfeitureRateOverideCreateDTO: BaseBulkAccountingOverrideDTO
    {
        public decimal? ForfeiturePercentage { get; set; }
        public DateTime? VestingDate { get; set; }

    }
}
