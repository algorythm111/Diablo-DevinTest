using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{

    [Table("EMS_PLAN_FMV_DEFINITION")]
    public partial class EMS_PLAN_FMV_DEFINITION
    {
        [Key]
        [Column(Order = 0)]
        public decimal STOCKOPTIONPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(30)]
        public string FMVTYPE { get; set; }

        [Required]
        [StringLength(1)]
        public string FMVBASIS { get; set; }

        [Required]
        [StringLength(1)]
        public string FMVDAYRULE { get; set; }

        [Required]
        [StringLength(1)]
        public string FMVCLOSEDMARKETRULE { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }

        public virtual EMS_PLAN_FMV_DEFINITION_TYPE EMS_PLAN_FMV_DEFINITION_TYPE { get; set; }
    }
}
