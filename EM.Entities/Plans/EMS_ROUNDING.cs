using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_ROUNDING")]
    public partial class EMS_ROUNDING
    {
        [Key]
        [Column(Order = 0)]
        public decimal ROUNDINGPURPOSECODE { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Required]
        [StringLength(5)]
        public string RULE { get; set; }

        [StringLength(10)]
        public string SHPAYRESCODE { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }

        public virtual EMS_ROUNDING_PURPOSE EMS_ROUNDING_PURPOSE { get; set; }
    }
}
