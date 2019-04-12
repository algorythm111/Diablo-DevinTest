using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Plans;

namespace EM.Entities.ESPP
{
    [Table("ESPP_PLAN_FMV_DEFINITION")]
    public partial class ESPP_PLAN_FMV_DEFINITION
    {
        [Key]
        [Column(Order = 0)]
        public decimal ESPPPLANID { get; set; }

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

        public virtual EMS_PLAN_FMV_DEFINITION_TYPE EMS_PLAN_FMV_DEFINITION_TYPE { get; set; }

        public virtual ESPP_PLAN ESPP_PLAN { get; set; }
    }
}
