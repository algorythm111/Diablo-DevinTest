using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Awards;
using EM.Entities.Plans;

namespace EM.Entities.Accounting
{
    [Table("EMS_PERF_SEGMENT_METRIC")]
    public partial class EMS_PERF_SEGMENT_METRIC
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EMS_PERF_SEGMENT_METRIC()
        {
            EMS_RS_AWARD_BANKING = new HashSet<EMS_RS_AWARD_BANKING>();
            EMS_SERVICE_PERIOD_OVERRIDES = new HashSet<EMS_SERVICE_PERIOD_OVERRIDE>();
            EMS_FORFEITURE_EXP_PERCENTAGES = new HashSet<EMS_FORFEITURE_EXP_PERCENTAGE>();
            EMS_RS_FAIR_VALUE_DETAILS = new HashSet<EMS_RS_FAIR_VALUE_DETAILS>();
        }

        [Key]
        public decimal SEGMENTMETRICID { get; set; }

        public decimal PERFSCHEDULEID { get; set; }

        public decimal UNIQUECYCLEID { get; set; }

        public decimal UNIQUEMETRICID { get; set; }

        [Required]
        [StringLength(100)]
        public string METRICNAME { get; set; }

        public double PERCENTOFSHARESGRANTED { get; set; }

        public decimal MINPERFFACTOR { get; set; }

        public decimal MAXPERFFACTOR { get; set; }

        public decimal ACTUALPERFFACTOR { get; set; }

        public decimal TIMEQUANTITY { get; set; }

        [Required]
        [StringLength(1)]
        public string TIMEUNIT { get; set; }

        public decimal PERCENTOFCYCLESHARES { get; set; }
        public decimal PERFFACTORCASHACCRUED { get; set; }        

        public decimal? PERFTREATMENTTYPEID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EMS_PERF_SCHEDULE EMS_PERF_SCHEDULE { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_RS_AWARD_BANKING> EMS_RS_AWARD_BANKING { get; set; }
        public virtual ICollection<EMS_SERVICE_PERIOD_OVERRIDE> EMS_SERVICE_PERIOD_OVERRIDES { get; set; }
        public virtual ICollection<EMS_FORFEITURE_EXP_PERCENTAGE> EMS_FORFEITURE_EXP_PERCENTAGES { get; set; }
        public virtual ICollection<EMS_RS_FAIR_VALUE_DETAILS> EMS_RS_FAIR_VALUE_DETAILS { get; set; }
    }
}
