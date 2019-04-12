using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_ITEM_CODE")]
    public partial class EMS_WORKFLOW_ITEM_CODE
    {
        public EMS_WORKFLOW_ITEM_CODE()
        {
            EMS_WORKFLOW_ITEM = new HashSet<EMS_WORKFLOW_ITEM>();
            EMS_WORKFLOW_NOTIFICATION = new HashSet<EMS_WORKFLOW_NOTIFICATION>();
            EMS_WORKFLOW_NOTIFICATION_LIST = new HashSet<EMS_WORKFLOW_NOTIFICATION_LIST>();
        }

        [Key]
        public decimal ITEMCODEID { get; set; }

        [Required]
        [StringLength(100)]
        public string ITEMCODE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal ITEMCODETYPEID { get; set; }

        public decimal? ROLEID { get; set; }

        public virtual ICollection<EMS_WORKFLOW_ITEM> EMS_WORKFLOW_ITEM { get; set; }

        public virtual ICollection<EMS_WORKFLOW_NOTIFICATION> EMS_WORKFLOW_NOTIFICATION { get; set; }

        public virtual ICollection<EMS_WORKFLOW_NOTIFICATION_LIST> EMS_WORKFLOW_NOTIFICATION_LIST { get; set; }

        public virtual EMS_WORKFLOW_ITEM_CODE_TYPE EMS_WORKFLOW_ITEM_CODE_TYPE { get; set; }
    }
}
