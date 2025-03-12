using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE_ACT_SETTING")]
    public partial class EMS_TERM_RULE_ACT_SETTING
    {
        [Key]
        [Column(Order = 0)]
        [ForeignKey(nameof(EMS_TERM_RULE))]
        public long TERMRULEID { get; set; }

        [Key]
        [Column(Order = 1)]
        [ForeignKey(nameof(EMS_TERM_RULE_QLF))]
        public long QUALIFICATIONID { get; set; }

        public int GRACEPERIOD { get; set; }

        [StringLength(1)]
        public string GRACEPERIODTYPE { get; set; }

        public virtual EMS_TERM_RULE EMS_TERM_RULE { get; set; }
        public virtual EMS_TERM_RULE_QLF EMS_TERM_RULE_QLF { get; set; }
    }
}
