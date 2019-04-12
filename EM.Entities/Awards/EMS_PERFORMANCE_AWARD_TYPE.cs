using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Accounting;

namespace EM.Entities.Awards
{
    [Table("EMS_PERFORMANCE_AWARD_TYPE")]
    public partial class EMS_PERFORMANCE_AWARD_TYPE
    {
        public EMS_PERFORMANCE_AWARD_TYPE()
        {
            EMS_PERF_SCHEDULE = new HashSet<EMS_PERF_SCHEDULE>();
            EMS_RS_AWARD = new HashSet<EMS_RS_AWARD>();
        }

        [Key]
        public decimal PERFAWARDTYPEID { get; set; }

        [StringLength(100)]
        public string PERFAWARDTYPEDESCR { get; set; }

        public virtual ICollection<EMS_PERF_SCHEDULE> EMS_PERF_SCHEDULE { get; set; }

        public virtual ICollection<EMS_RS_AWARD> EMS_RS_AWARD { get; set; }
    }
}
