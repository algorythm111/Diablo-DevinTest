using EM.Entities.Accounting;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_FAIR_VALUE_DETAILS")]
    public partial class EMS_RS_FAIR_VALUE_DETAILS
    {
        public decimal AWARDID { get; set; }

        public DateTime ASOFDATE { get; set; }

        [StringLength(21)]
        public string FAIRMARKETVALUE { get; set; }

        [StringLength(21)]
        public string PURCHASEPRICE { get; set; }

        [StringLength(21)]
        public string FAIRVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? TRANCHEDATE { get; set; }

        public string ACCOUNTINGSTANDARD { get; set; }

        [Key]
        public decimal RSFVID { get; set; }
        public decimal? PerfScheduleId { get; set; }
        public decimal? SegmentMetricId { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
        public virtual EMS_PERF_SCHEDULE EMS_PERF_SCHEDULE { get; set; }
        public virtual EMS_PERF_SEGMENT_METRIC EMS_PERF_SEGMENT_METRIC { get; set; }
    }
}
