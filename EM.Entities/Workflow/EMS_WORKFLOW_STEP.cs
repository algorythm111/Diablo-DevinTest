using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_STEP")]
    public partial class EMS_WORKFLOW_STEP
    {
        [Key]
        public decimal WORKFLOWSTEPID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal SEQUENCENO { get; set; }

        public decimal PARENTWORKFLOWITEMID { get; set; }

        public decimal CHILDWORKFLOWITEMID { get; set; }

        [Required]
        [StringLength(1)]
        public string PROCESSIMMEDIATELYFLAG { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_WORKFLOW_ITEM EMS_WORKFLOW_ITEM { get; set; }

        public virtual EMS_WORKFLOW_ITEM EMS_WORKFLOW_ITEM1 { get; set; }
    }
}
