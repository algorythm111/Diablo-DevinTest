using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Securities
{
    [Table("EMS_BLACKOUT_PERIOD_CATEGORIES")]
    public partial class EMS_BLACKOUT_PERIOD_CATEGORIES
    {
        [Key]
        [Column(Order = 0)]
        public decimal BLACKOUTPERIODID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal LOOKUPID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual EMS_BLACKOUT_PERIOD EMS_BLACKOUT_PERIOD { get; set; }
    }
}
