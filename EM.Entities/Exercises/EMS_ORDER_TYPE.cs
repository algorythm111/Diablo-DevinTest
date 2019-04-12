using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Exercises
{
    [Table("EMS_ORDER_TYPE")]
    public partial class EMS_ORDER_TYPE
    {
        public EMS_ORDER_TYPE()
        {
            EMS_ORDER = new HashSet<EMS_ORDER>();
        }

        [Key]
        public decimal ORDERTYPEID { get; set; }

        [Required]
        [StringLength(50)]
        public string ORDERTYPEDESCR { get; set; }

        public virtual ICollection<EMS_ORDER> EMS_ORDER { get; set; }
    }
}
