using System;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride
{
    /// <summary>
    /// This class represent all data-points for forfeitureRate override to update
    /// </summary>
    public class ForfeitureRateOverrideUpdate
    {
        public long? ForfeitureRateId { get; set; }
        public decimal? ForfeiturePercentage { get; set; }

    }
}
