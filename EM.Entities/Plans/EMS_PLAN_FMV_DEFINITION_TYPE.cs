using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.ESPP;

namespace EM.Entities.Plans
{
    [Table("EMS_PLAN_FMV_DEFINITION_TYPE")]
    public partial class EMS_PLAN_FMV_DEFINITION_TYPE
    {
        public EMS_PLAN_FMV_DEFINITION_TYPE()
        {
            EMS_PLAN_FMV_DEFINITION = new HashSet<EMS_PLAN_FMV_DEFINITION>();
            ESPP_PLAN_FMV_DEFINITION = new HashSet<ESPP_PLAN_FMV_DEFINITION>();
        }

        [Key]
        [StringLength(30)]
        public string FMVTYPE { get; set; }

        [Required]
        [StringLength(200)]
        public string FMVDESCRIPTION { get; set; }

        [Required]
        [StringLength(1)]
        public string CATEGORY { get; set; }

        public decimal SORTORDER { get; set; }

        public virtual ICollection<EMS_PLAN_FMV_DEFINITION> EMS_PLAN_FMV_DEFINITION { get; set; }

        public virtual ICollection<ESPP_PLAN_FMV_DEFINITION> ESPP_PLAN_FMV_DEFINITION { get; set; }
    }
}
