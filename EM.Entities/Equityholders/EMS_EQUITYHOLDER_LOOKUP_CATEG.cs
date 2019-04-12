using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQUITYHOLDER_LOOKUP_CATEG")]
    public partial class EMS_EQUITYHOLDER_LOOKUP_CATEG
    {
        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal LOOKUPCATEGORYID { get; set; }

        public decimal? LOOKUPID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string FLAG_PARTSRECORD { get; set; }

        public virtual BS__LOOKUP_CATEGORY BS__LOOKUP_CATEGORY { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
