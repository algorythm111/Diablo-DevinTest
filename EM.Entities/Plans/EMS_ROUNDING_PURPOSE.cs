using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_ROUNDING_PURPOSE")]
    public partial class EMS_ROUNDING_PURPOSE
    {
        public EMS_ROUNDING_PURPOSE()
        {
            EMS_ROUNDING = new HashSet<EMS_ROUNDING>();
        }

        [Key]
        public decimal ROUNDINGPURPOSECODE { get; set; }

        [StringLength(50)]
        public string ROUNDINGPURPOSE { get; set; }

        [Required]
        [StringLength(1)]
        public string ROUNDINGCATEGORY { get; set; }

        public decimal SORTORDER { get; set; }

        public virtual ICollection<EMS_ROUNDING> EMS_ROUNDING { get; set; }
    }
}
