using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE_AWARDTYPE")]
    public partial class EMS_TERM_RULE_AWARDTYPE
    {
        [Key]
        [Column(Order = 0)]
        [ForeignKey(nameof(EMS_TERM_RULE))]
        public long TERMRULEID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(5)]
        public string AWARDTYPECODE { get; set; }


        public virtual EMS_TERM_RULE EMS_TERM_RULE { get; set; }
    }
}
