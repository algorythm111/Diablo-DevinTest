using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Users;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_QUEUE")]
    public partial class EMS_WORKFLOW_QUEUE
    {
        [Key]
        public decimal WORKFLOWQUEUEID { get; set; }

        public decimal WORKFLOWTYPEID { get; set; }

        public decimal WORKFLOWITEMID { get; set; }

        public decimal? TRANSACTIONID { get; set; }

        public decimal USERID { get; set; }

        public decimal ROLEID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUSCODE { get; set; }

        public DateTime ASOFDATE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string AUTOUPDATESTATUSCODE { get; set; }

        public decimal DAYSBEFOREEVENT { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual EMS_WORKFLOW_ITEM EMS_WORKFLOW_ITEM { get; set; }

        public virtual EMS_WORKFLOW_TYPE EMS_WORKFLOW_TYPE { get; set; }
    }
}
