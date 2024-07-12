using EM.Entities.EquityHolderAttribute;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING")]
    public partial class BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING
    {
        [Key]
        [Column(Order = 0)]
        public Guid RULEUID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal PARTICIPANTATTRIBUTEID { get; set; }

        [Key]
        [Column(Order = 2)]
        public string PARTICIPANTATTRIBUTEVALUE { get; set; }

        [ForeignKey("RULEUID")]
        public virtual BS__EMS_COMPANY_RULE BS__EMS_Company_Rule { get; set; }

        [ForeignKey("PARTICIPANTATTRIBUTEID")]
        public virtual EMS_EQUITYHOLDER_ATTRIBUTE EMS_Participant_Attribute { get; set; }
    }
}
