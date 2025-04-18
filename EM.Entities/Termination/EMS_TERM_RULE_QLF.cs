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

        public long ACTIONID { get; set; }


        public virtual EMS_TERM_RULE EMS_TERM_RULE { get; set; }

        [ForeignKey(nameof(ACTIONID))]
        public virtual EMS_TERM_RULE_ACTION EMS_TERM_RULE_ACTION { get; set; }
   }
}
