using System;

namespace EM.DTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// This class represent all data-points for fair value override.
    /// </summary>
    public class FairValueDTO : BaseBulkAccountingOverrideDTO
    {
        public long? OverrideId { get; set; }
        public decimal? FairValue { get; set; }
        public DateTime? VestDate { get; set; }
        public decimal? Metric { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? MarketPrice  { get; set; }
    }
}
