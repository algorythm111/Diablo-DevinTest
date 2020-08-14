using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_ITEM")]
    public partial class EMS_WORKFLOW_ITEM
    {
        public EMS_WORKFLOW_ITEM()
        {
            EMS_WORKFLOW_STEP = new HashSet<EMS_WORKFLOW_STEP>();
            EMS_WORKFLOW_STEP1 = new HashSet<EMS_WORKFLOW_STEP>();
            EMS_WORKFLOW_QUEUE = new HashSet<EMS_WORKFLOW_QUEUE>();
        }

        [Key]
        public decimal WORKFLOWITEMID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal WORKFLOWTYPEID { get; set; }

        public decimal ITEMCODEID { get; set; }

        [StringLength(4000)]
        public string ITEMHANDLER { get; set; }

        [StringLength(255)]
        public string DESCR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(4000)]
        public string SYSTEMMESSAGEHANDLER { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_WORKFLOW_STEP> EMS_WORKFLOW_STEP { get; set; }

        public virtual ICollection<EMS_WORKFLOW_STEP> EMS_WORKFLOW_STEP1 { get; set; }

        public virtual EMS_WORKFLOW_ITEM_CODE EMS_WORKFLOW_ITEM_CODE { get; set; }

        public virtual EMS_WORKFLOW_TYPE EMS_WORKFLOW_TYPE { get; set; }

        public virtual ICollection<EMS_WORKFLOW_QUEUE> EMS_WORKFLOW_QUEUE { get; set; }
    }
}
