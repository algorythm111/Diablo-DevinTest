using System;

namespace EM.BusinessLogic.Awards
{
    public class MobilityTaxItem
    {
        public decimal CalculatedMobility { get; set; }
        public DateTime FromDate { get; set; }
        public int? GrantId { get; set; }
        public decimal? ManualMobility { get; set; }
        public int? Id { get; set; }
        public int? RsAwardId { get; set; }
        public int TaxGroupLookupId { get; set; }
        public string TaxGroupName { get; set; }
        public DateTime ToDate { get; set; }
    }
}