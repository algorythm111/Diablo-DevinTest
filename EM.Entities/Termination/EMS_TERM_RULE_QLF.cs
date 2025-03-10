using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE_QLF")]
    public partial class EMS_TERM_RULE_QLF
    {
        [Key]
        [Column(Order = 0)]
        [ForeignKey(nameof(EMS_TERM_RULE))]
        public long TERMRULEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public int SORTORDER { get; set; }

        public string EXPRESSION { get; set; }

        [StringLength(1)]
        public string TERMINATIONACTION { get; set; }


        public virtual EMS_TERM_RULE EMS_TERM_RULE { get; set; }
    }
}
