using System;
using EM.Entities.Lookups;

namespace EM.Entities.Awards
{
    public class EMS_GRANT_MOBILITY_TAXATION
    {
        public decimal CALCULATEDMOBILITY { get; set; }
        public DateTime FROMDATE { get; set; }
        public decimal? GRANTID { get; set; }
        public int ID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? MANUALMOBILITY { get; set; }
        public decimal? RSAWARDID { get; set; }
        public decimal TAXGROUPLOOKUPID { get; set; }
        public DateTime TODATE { get; set; }
        
        public int? SEGMENTNUMBER { get; set; }
        public string VESTDATES { get; set; }

        public int? NUMERATOR { get; set; }

        public int? DENOMINATOR { get; set; }

        public int? MOBILITYSETTINGTYPE { get; set; }
        public virtual BS__EMS_OPTION_GRANT Grant { get; set; }
        public virtual EMS_RS_AWARD RsAward { get; set; }
        public virtual BS__LOOKUP_VALUE TaxGroupLookup { get; set; }
    }
}