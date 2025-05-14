using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE_ACTION")]
    public partial class EMS_TERM_RULE_ACTION
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ACTIONID { get; set; }

        [StringLength(1)]
        public string TERMINATIONACTION { get; set; }

        public int? GRACEPERIOD { get; set; }

        [StringLength(1)]
        public string GRACEPERIODUNIT { get; set; }

        public int? OPTIONEXPIRATION { get; set; }

        [StringLength(1)]
        public string OPTIONEXPIRATIONUNIT { get; set; }

        [ForeignKey(nameof(BS__LOOKUP_VALUE))]
        public decimal? FLIPTERMTYPELOOKUPID { get; set; }

        [ForeignKey(nameof(EMS_TERM_RULE_PRORATION))]
        public long? PRORATIONID { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual EMS_TERM_RULE_PRORATION EMS_TERM_RULE_PRORATION { get; set; }

        [InverseProperty(nameof(EMS_TERM_RULE.EMS_TERM_RULE_ACTION))]
        public virtual ICollection<EMS_TERM_RULE> TerminationRule { get; set; } = new HashSet<EMS_TERM_RULE>();

        [InverseProperty(nameof(EMS_TERM_RULE_QLF.EMS_TERM_RULE_ACTION))]
        public virtual ICollection<EMS_TERM_RULE_QLF> Qualification { get; set; } = new HashSet<EMS_TERM_RULE_QLF>();
    }
}
