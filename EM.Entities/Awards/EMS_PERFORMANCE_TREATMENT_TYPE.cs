using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_PERFORMANCE_TREATMENT_TYPE")]
    public partial class EMS_PERFORMANCE_TREATMENT_TYPE
    {
        public EMS_PERFORMANCE_TREATMENT_TYPE()
        {
            EMS_RS_AWARD = new HashSet<EMS_RS_AWARD>();
        }

        [Key]
        public decimal PERFTREATMENTTYPEID { get; set; }

        [StringLength(100)]
        public string PERFTREATMENTTYPEDESC { get; set; }

        public virtual ICollection<EMS_RS_AWARD> EMS_RS_AWARD { get; set; }
    }
}
