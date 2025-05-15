using System;
using System.Collections.Generic;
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

        public decimal? CONSTANTRATIOOF { get; set; }

        [Required]
        [StringLength(1)]
        public string TRANCHESPRORATE { get; set; }

        [StringLength(1)]
        public string VESTINGONPRORATEDSHARES { get; set; }

        public int? TERMINATIONDATEPLUSMONTHS { get; set; }

        [Required]
        [StringLength(5)]
        public string ROUNDINGRULE { get; set; }

        [Required]
        public int ROUNDINGBASE { get; set; }

        public DateTime SYSENTRYDATE { get; set; } = DateTime.Now;

        public DateTime? LASTMODDATETIME { get; set; }

        public long LASTMODUSERID { get; set; }

        public virtual EMS_TERM_RULE_PRORATION_LINEAR EMS_TERM_RULE_PRORATION_LINEAR { get; set; }

        [InverseProperty(nameof(EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION))]
        public virtual ICollection<EMS_TERM_RULE_ACTION> Actions { get; set; } = new HashSet<EMS_TERM_RULE_ACTION>();
    }
}