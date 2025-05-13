using System;
using EM.Entities.Lookups;

namespace EM.Entities.Awards
{
    public class EMS_GRANT_MOBILITY_TAXATION
    {
        public decimal CalculatedMobility { get; set; }
        public int CompanyId { get; set; }
        public DateTime FromDate { get; set; }
        public int GrantId { get; set; }
        public int Id { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal? ManualMobility { get; set; }
        public int TaxGroupLookupId { get; set; }
        public DateTime ToDate { get; set; }
        
        public BS__EMS_OPTION_GRANT Grant { get; set; }
        public BS__LOOKUP_VALUE TaxGroupLookup { get; set; }
    }
}