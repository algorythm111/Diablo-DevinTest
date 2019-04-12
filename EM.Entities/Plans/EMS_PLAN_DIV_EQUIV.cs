using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_PLAN_DIV_EQUIV")]
    public partial class EMS_PLAN_DIV_EQUIV
    {
        [Key]
        [Column(Order = 0)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(5)]
        public string RESTRICTEDSTOCKTYPECODE { get; set; }

        [Required]
        [StringLength(1)]
        public string DIVEQUIV { get; set; }

        [Required]
        [StringLength(1)]
        public string DEVESTINGMETHOD { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
