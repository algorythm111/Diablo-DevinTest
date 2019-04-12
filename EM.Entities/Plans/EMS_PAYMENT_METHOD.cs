using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_PAYMENT_METHOD")]
    public partial class EMS_PAYMENT_METHOD
    {
        public EMS_PAYMENT_METHOD()
        {
            EMS_PLAN_PAYMENT_METHOD = new HashSet<EMS_PLAN_PAYMENT_METHOD>();
        }

        [Key]
        [Column(Order = 0)]
        [StringLength(10)]
        public string AWARDTYPE { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(10)]
        public string ITEM { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(10)]
        public string METHOD { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWEDFLAG { get; set; }

        public virtual ICollection<EMS_PLAN_PAYMENT_METHOD> EMS_PLAN_PAYMENT_METHOD { get; set; }
    }
}
