using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE_PRORATION_LINEAR")]
    public partial class EMS_TERM_RULE_PRORATION_LINEAR
    {
        [Key]
        [ForeignKey(nameof(EMS_TERM_RULE_PRORATION))]
        public long PRORATIONID { get; set; }

        [StringLength(1)]
        public string NUMERATORROUNDING { get; set; }

        [StringLength(1)]
        public string NUMERATORSTARTDATE { get; set; }

        [StringLength(1)]
        public string NUMERATORSTARTDATETYPE { get; set; }

        [StringLength(1)]
        public string NUMERATORENDDATE { get; set; }

        [StringLength(1)]
        public string DENOMINATORROUNDING { get; set; }

        [StringLength(1)]
        public string DENOMINATORSTARTDATE { get; set; }

        [StringLength(1)]
        public string DENOMINATORSTARTDATETYPE { get; set; }

        [StringLength(1)]
        public string DENOMINATORENDDATE { get; set; }

        [StringLength(1)]
        public string DENOMINATORENDDATETYPE { get; set; }

        public int? MONTHSCONSTANT { get; set; }

        public virtual EMS_TERM_RULE_PRORATION EMS_TERM_RULE_PRORATION { get; set; }
    }
}