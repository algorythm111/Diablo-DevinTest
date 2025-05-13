using System;

namespace EM.DTO.Awards
{
    public class MobilityTaxItemDTO
    {
        public decimal CalculatedMobility { get; set; }
        public DateTime FromDate { get; set; }
        public decimal? ManualMobility { get; set; }
        public int Id { get; set; }
        public int TaxGroupLookupId { get; set; }
        public DateTime ToDate { get; set; }
    }
}