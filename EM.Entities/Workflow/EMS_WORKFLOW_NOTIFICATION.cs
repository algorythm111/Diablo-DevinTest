using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_NOTIFICATION")]
    public partial class EMS_WORKFLOW_NOTIFICATION
    {
        public EMS_WORKFLOW_NOTIFICATION()
        {
            EMS_WORKFLOW_NOTIFICATION_LIST = new HashSet<EMS_WORKFLOW_NOTIFICATION_LIST>();
        }

        [Key]
        public decimal NOTIFICATIONID { get; set; }

        [Required]
        [StringLength(250)]
        public string FROMADDRESS { get; set; }

        [Required]
        [StringLength(500)]
        public string SUBJECT { get; set; }

        [Required]
        [StringLength(4000)]
        public string MESSAGE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? ITEMCODEID { get; set; }

        public decimal DAYSBEFOREEVENT { get; set; }

        [StringLength(1)]
        public string ENABLENOTIFICATION { get; set; }

        [Required]
        [StringLength(1)]
        public string USESYSTEMMESSAGE { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_WORKFLOW_ITEM_CODE EMS_WORKFLOW_ITEM_CODE { get; set; }

        public virtual ICollection<EMS_WORKFLOW_NOTIFICATION_LIST> EMS_WORKFLOW_NOTIFICATION_LIST { get; set; }
    }
}
