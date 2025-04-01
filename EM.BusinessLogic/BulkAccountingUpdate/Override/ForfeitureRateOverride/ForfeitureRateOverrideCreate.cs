using System;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride
{
    /// <summary>
    /// This class represent all data-points for forfeitureRate override to create
    /// </summary>
    public class ForfeitureRateOverrideCreate : BaseBulkAccountingOverride
    {
        public decimal? ForfeiturePercentage { get; set; }
        public DateTime? VestingDate { get; set; }
    }
}
