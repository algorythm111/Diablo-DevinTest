using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_TERM_OVR")]
    public partial class EMS_RS_TERM_OVR
    {
        [Key]
        [Column(Order = 0)]
        public decimal RSAWARDID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }
        
        public decimal TERMINATIONTYPELOOKUPID { get; set; }

        public decimal? SHARESCANCELLED { get; set; }

        [StringLength(1)]
        public string TERMINATIONACTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }

        [ForeignKey(nameof(TERMINATIONTYPELOOKUPID))]
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }
    }
}
