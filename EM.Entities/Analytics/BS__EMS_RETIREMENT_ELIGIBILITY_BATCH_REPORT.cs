using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Plans;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Analytics
{
    [Table("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT")]
    public partial class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT
    {
        [Key]
        [Column(Order = 0)]
        public decimal BATCHNO { get; set; }

        [Key]
        [Column(Order = 1)]
        public int GRANTNO { get; set; }

        public DateTime REDATE { get; set; }

        public DateTime? TAXATIONREDATE { get; set; }

        [StringLength(1)]
        public string ISAWARD { get; set; }

        public Guid RULEUID { get; set; }

        public Guid? TAXATIONRULEUID { get; set; }

        [ForeignKey("BATCHNO")]
        public virtual BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS { get; set; }

        // Navigation properties
        [ForeignKey("PARTICIPANTID")]
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        [ForeignKey("RULEID")]
        public virtual BS__EMS_COMPANY_RULE BS__EMS_COMPANY_RULE_RE { get; set; }

        [ForeignKey("TAXATIONRULEID")]
        public virtual BS__EMS_COMPANY_RULE BS__EMS_COMPANY_RULE_TAXRE { get; set; }

    }
}
