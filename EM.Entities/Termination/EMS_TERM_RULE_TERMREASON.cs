using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE_TERMREASON")]
    public partial class EMS_TERM_RULE_TERMREASON
    {
        [Key]
        [Column(Order = 0)]
        [ForeignKey(nameof(EMS_TERM_RULE))]
        public long TERMRULEID { get; set; }

        [Key]
        [Column(Order = 1)]
        [ForeignKey(nameof(BS__LOOKUP_VALUE))]
        public decimal TERMREASONLOOKUPID { get; set; }

        public virtual EMS_TERM_RULE EMS_TERM_RULE { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }
    }
}
