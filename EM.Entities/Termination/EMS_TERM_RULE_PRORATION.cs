using EM.BusinessLogic.Termination;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE_PRORATION")]
    public partial class EMS_TERM_RULE_PRORATION
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long PRORATIONID { get; set; }

        [ForeignKey(nameof(EMS_TERM_RULE))]
        public long? TERMRULEID { get; set; }

        [ForeignKey(nameof(EMS_TERM_RULE_QLF))]
        public long? QUALIFICATIONID { get; set; }

        public decimal? CONSTANTRATIOOF { get; set; }

        [Required]
        [StringLength(1)]
        public string USEPERFORMANCEPERIODFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string INCLUDEENDDATEINPRORATION { get; set; }

        [Required]
        [StringLength(1)]
        public string TRANCHESPRORATE { get; set; }

        [StringLength(1)]
        public string CREDITFORPARTIALMONTHS { get; set; }

        public int? CREDITFORMONTHOFSERVICEDAY { get; set; }

        [StringLength(1)]
        public string HISTORICALPERIODS { get; set; }

        [StringLength(1)]
        public string USEMINIMUMREQUIREDSERVICEPERIOD { get; set; }

        public int? MINIMUMACTIVEPERIOD { get; set; }

        [StringLength(1)]
        public string MINIMUMACTIVETIMEUNIT { get; set; }

        [StringLength(1)]
        public string VESTINGONPRORATEDSHARES { get; set; }

        public int? TERMINATIONDATEPLUSMONTHS { get; set; }

        [StringLength(1)]
        public string USEESTIMATEDPERFORMANCERULEQUANTITYFACTOR { get; set; }

        public DateTime SYSENTRYDATE { get; set; } = DateTime.Now;

        public DateTime? LASTMODDATETIME { get; set; }

        public long LASTMODUSERID { get; set; }

        public virtual EMS_TERM_RULE EMS_TERM_RULE { get; set; }
        public virtual EMS_TERM_RULE_QLF EMS_TERM_RULE_QLF { get; set; }
        public virtual EMS_TERM_RULE_PRORATION_LINEAR EMS_TERM_RULE_PRORATION_LINEAR { get; set; }
    }
}