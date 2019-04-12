using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_TYPE")]
    public partial class EMS_WORKFLOW_TYPE
    {
        public EMS_WORKFLOW_TYPE()
        {
            EMS_WORKFLOW_ITEM = new HashSet<EMS_WORKFLOW_ITEM>();
            EMS_WORKFLOW_QUEUE = new HashSet<EMS_WORKFLOW_QUEUE>();
        }

        [Key]
        public decimal WORKFLOWTYPEID { get; set; }

        [StringLength(50)]
        public string WORKFLOWTYPE { get; set; }

        public virtual ICollection<EMS_WORKFLOW_ITEM> EMS_WORKFLOW_ITEM { get; set; }

        public virtual ICollection<EMS_WORKFLOW_QUEUE> EMS_WORKFLOW_QUEUE { get; set; }
    }
}
