using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_NOTIFICATION_LIST")]
    public partial class EMS_WORKFLOW_NOTIFICATION_LIST
    {
        [Key]
        public decimal LISTID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal ITEMCODEID { get; set; }

        public decimal USERID { get; set; }

        public decimal ROLEID { get; set; }

        [StringLength(250)]
        public string EMAILADDRESS { get; set; }

        public decimal NOTIFICATIONID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_WORKFLOW_ITEM_CODE EMS_WORKFLOW_ITEM_CODE { get; set; }

        public virtual EMS_WORKFLOW_NOTIFICATION EMS_WORKFLOW_NOTIFICATION { get; set; }
    }
}
