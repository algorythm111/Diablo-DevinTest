using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_PROP_PLAN_PAYMENT_METHOD")]
    public class EMS_PROP_PLAN_PAYMENT_METHOD
    {
        [Key]
        [Column(Order = 0)]
        public decimal PROPOSEDPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(10)]
        public string AWARDTYPE { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(10)]
        public string ITEM { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(10)]
        public string METHOD { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWEDFLAG { get; set; }

        public virtual EMS_PROPOSED_PLAN EMS_PROPOSED_PLAN { get; set; }

        public virtual EMS_PAYMENT_METHOD EMS_PAYMENT_METHOD { get; set; }
    }
}
