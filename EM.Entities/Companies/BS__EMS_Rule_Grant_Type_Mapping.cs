using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using EM.Entities.Awards;
using EM.Entities.Plans;

namespace EM.Entities.Companies
{
    [Table("BS__EMS_RULE_GRANT_TYPE_MAPPING")]
    public partial class BS__EMS_RULE_GRANT_TYPE_MAPPING
    {
        [Key]
        [Column(Order = 0)]
        public decimal EMSAWARDTYPEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public long RULEUID { get; set; }

        [ForeignKey("RULEUID")]
        public virtual BS__EMS_COMPANY_RULE BS__EMS_Company_Rule { get; set; }

        [ForeignKey("EMSAWARDTYPEID")]
        public virtual EMS_AWARD_TYPE EMS_AWARD_TYPE { get; set; }
    }
}
