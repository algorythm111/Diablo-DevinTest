using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE_QLF")]
    public partial class EMS_TERM_RULE_QLF
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long QUALIFICATIONID { get; set; }

        [ForeignKey(nameof(EMS_TERM_RULE))]
        public long TERMRULEID { get; set; }

        public int SORTORDER { get; set; }

        public string EXPRESSION { get; set; }

        [StringLength(1)]
        public string TERMINATIONACTION { get; set; }


        public virtual EMS_TERM_RULE EMS_TERM_RULE { get; set; }


        [InverseProperty(nameof(EMS_TERM_RULE_ACT_SETTING.EMS_TERM_RULE_QLF))]
        public virtual ICollection<EMS_TERM_RULE_ACT_SETTING> ActionSetting { get; set; } = new HashSet<EMS_TERM_RULE_ACT_SETTING>();
    }
}
