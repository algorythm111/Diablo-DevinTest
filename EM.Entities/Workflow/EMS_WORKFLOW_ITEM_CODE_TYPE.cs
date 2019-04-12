using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_WORKFLOW_ITEM_CODE_TYPE")]
    public partial class EMS_WORKFLOW_ITEM_CODE_TYPE
    {
        public EMS_WORKFLOW_ITEM_CODE_TYPE()
        {
            EMS_WORKFLOW_ITEM_CODE = new HashSet<EMS_WORKFLOW_ITEM_CODE>();
        }

        [Key]
        public decimal ITEMCODETYPEID { get; set; }

        [Required]
        [StringLength(100)]
        public string ITEMCODETYPE { get; set; }

        public virtual ICollection<EMS_WORKFLOW_ITEM_CODE> EMS_WORKFLOW_ITEM_CODE { get; set; }
    }
}
