using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.GrantAttribute;

namespace EM.Entities.Termination
{
    public partial class EMS_TERM_RULE_QLF_COND
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long CONDITIONID { get; set; }

        [Required]
        [ForeignKey(nameof(Qualification))]
        public long QUALIFICATIONID { get; set; }

        [Required]
        public int SORTORDER { get; set; }

        [MaxLength(3)]
        public string LOGICOPERATOR { get; set; }

        [Required]
        [ForeignKey(nameof(Criteria))]
        public long CRITERIAID { get; set; }

        [Required]
        [MaxLength(10)]
        public string OPERATOR { get; set; }

        public DateTime? DATEAVALUE { get; set; }

        public DateTime? DATEBVALUE { get; set; }

        public decimal? NUMBERVALUE { get; set; }

        [MaxLength(1)]
        public string NUMBERVALUEUNIT { get; set; }

        [MaxLength(4000)]
        public string TEXTVALUE { get; set; }

        [ForeignKey(nameof(EquityHolderAttribute))]
        public long? EQUITYHOLDERATTRIBUTEID { get; set; }

        [ForeignKey(nameof(GrantAttribute))]
        public long? GRANTATTRIBUTEID { get; set; }

        public virtual EMS_TERM_RULE_QLF Qualification { get; set; }
        public virtual EMS_TERM_RULE_QLF_CRIT Criteria { get; set; }
        public virtual EMS_EQUITYHOLDER_ATTRIBUTE EquityHolderAttribute { get; set; }
        public virtual EMS_GRANT_ATTRIBUTE GrantAttribute { get; set; }


        [InverseProperty(nameof(EMS_TERM_RULE_QLF_COND_ARG.Condition))]
        public virtual ICollection<EMS_TERM_RULE_QLF_COND_ARG> Arguments { get; set; } = new HashSet<EMS_TERM_RULE_QLF_COND_ARG>();
    }
}
