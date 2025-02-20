using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.BusinessLogic.Documents;
using EM.Entities.Lookups;

namespace EM.Entities.Awards
{
    [Table("EMS_OPT_TERM_OVR")]
    public partial class EMS_OPT_TERM_OVR
    {
        [Key]
        [Column(Order = 0)]
        public decimal GRANTID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        public decimal TERMINATIONTYPELOOKUPID { get; set; }

        public decimal? SHARESCANCELLED { get; set; }

        [StringLength(1)]
        public string ACCELVEST { get; set; }

        public DateTime? EXPIRATIONDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }

        [ForeignKey(nameof(TERMINATIONTYPELOOKUPID))]
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }
    }
}
