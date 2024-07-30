using EM.Entities.EquityHolderAttribute;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING")]
    public partial class BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING
    {
        [Key]
        [Column(Order = 0)]
        public long RULEUID { get; set; }

        [Key]
        [Column(Order = 1)]
        public long EQUITYHOLDERATTRIBUTEID { get; set; }

        [Key]
        [Column(Order = 2)]
        public string EQUITYHOLDERATTRIBUTEVALUE { get; set; }

        [ForeignKey("RULEUID")]
        public virtual BS__EMS_COMPANY_RULE BS__EMS_Company_Rule { get; set; }

        [ForeignKey("EQUITYHOLDERATTRIBUTEID")]
        public virtual EMS_EQUITYHOLDER_ATTRIBUTE EMS_EQUITYHOLDER_ATTRIBUTE { get; set; }
    }
}
