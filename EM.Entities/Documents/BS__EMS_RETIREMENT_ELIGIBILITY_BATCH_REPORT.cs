using EM.DTO.Documents.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using EM.Entities.Companies;
using EM.Entities.Equityholders;

namespace EM.Entities.Documents
{
    [Table("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT")]
    public partial class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT
    {
        public int BatchNo { get; set; }

        public int GrantNo { get; set; }

        public DateTime REDate { get; set; }

        public DateTime TaxationRe{ get; set; }

        public int PARTICIPANTID { get; set; }

        public Guid RULEID { get; set; }

        public Guid TaxationRuleId { get; set; }

        [ForeignKey("BatchNo")]
        public virtual BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS BS__EMS_Retirement_Eligibility_Batch_Process { get; set; }

        // Navigation properties
        [ForeignKey("ParticipantId")]
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        [ForeignKey("RuleId")]
        public virtual BS__EMS_COMPANY_RULE BS__EMS_COMPANY_RULE { get; set; }
        
        [ForeignKey("TaxationRuleId")]
        public virtual BS__EMS_COMPANY_RULE BS__EMS_COMPANY_RULE2 { get; set; }
    }
}
