using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Plans;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE_PLAN")]
    public partial class EMS_TERM_RULE_PLAN
    {
        [Key]
        [Column(Order = 0)]
        [ForeignKey(nameof(EMS_TERM_RULE))]
        public long TERMRULEID { get; set; }

        [Key]
        [Column(Order = 1)]
        [ForeignKey(nameof(BS__EMS_STOCK_OPTION_PLAN))]
        public decimal STOCKOPTIONPLANID { get; set; }

        public virtual EMS_TERM_RULE EMS_TERM_RULE { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
