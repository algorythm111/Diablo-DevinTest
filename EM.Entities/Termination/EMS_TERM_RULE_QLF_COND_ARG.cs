using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Termination
{
    public class EMS_TERM_RULE_QLF_COND_ARG
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ARGUMENTID { get; set; }

        [Required]
        public long CONDITIONID { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int SORTORDER { get; set; }

        [Required]
        public long CRITERIAID { get; set; }

        [ForeignKey(nameof(CONDITIONID))]
        public virtual EMS_TERM_RULE_QLF_COND Condition { get; set; }

        [ForeignKey(nameof(CRITERIAID))]
        public virtual EMS_TERM_RULE_QLF_CRIT Criteria { get; set; }
    }
}
