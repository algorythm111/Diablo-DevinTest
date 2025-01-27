using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Termination
{
    [Table("EMS_TERM_RULE")]
    public partial class EMS_TERM_RULE
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TERMRULEID { get; set; }

        [ForeignKey(nameof(BS__EMS_COMPANY))]
        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(100)]
        public string TERMRULENAME { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime SYSENTRYDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public long LASTMODUSERID { get; set; }


        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        [InverseProperty(nameof(EMS_TERM_RULE_AWARDTYPE.EMS_TERM_RULE))]
        public virtual ICollection<EMS_TERM_RULE_AWARDTYPE> AwardTypes { get; set; } = new HashSet<EMS_TERM_RULE_AWARDTYPE>();

        [InverseProperty(nameof(EMS_TERM_RULE_PLAN.EMS_TERM_RULE))]
        public virtual ICollection<EMS_TERM_RULE_PLAN> Plans { get; set; } = new HashSet<EMS_TERM_RULE_PLAN>();

        [InverseProperty(nameof(EMS_TERM_RULE_TERMREASON.EMS_TERM_RULE))]
        public virtual ICollection<EMS_TERM_RULE_TERMREASON> TerminationReasons { get; set; } = new HashSet<EMS_TERM_RULE_TERMREASON>();
    }
}
