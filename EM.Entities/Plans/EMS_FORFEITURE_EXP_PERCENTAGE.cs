using EM.Entities.Accounting;
using EM.Entities.Companies;
using EM.Entities.Lookups;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_FORFEITURE_EXP_PERCENTAGE")]
    public partial class EMS_FORFEITURE_EXP_PERCENTAGE
    {
        [Key]
        public decimal FORFEITUREEXPPCTID { get; set; }

        public DateTime ASOFDATE { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? EXPERIENCEGROUPID { get; set; }

        public decimal? VESTINGYEARS { get; set; }

        public decimal? STATISTICALFORFEITUREPCT { get; set; }

        public decimal? FORFEITUREPCT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string ALLEXPERIENCEGROUPS { get; set; }

        [StringLength(1)]
        public string ALLVESTINGYEARS { get; set; }

        public DateTime? BEGINDATE { get; set; }

        public decimal? SAMPLEYEARS { get; set; }

        public decimal? AWARDID { get; set; }

        [StringLength(5)]
        public string AWARDTYPE { get; set; }

        public int? METRICNUMBER { get; set; }

        public decimal? PerfScheduleId { get; set; }

        public decimal? SegmentMetricId { get; set; }

        public DateTime? VESTINGDATE { get; set; }

        public string FORFEITUREMETHOD { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual EMS_PERF_SCHEDULE EMS_PERF_SCHEDULE { get; set; }

        public virtual EMS_PERF_SEGMENT_METRIC EMS_PERF_SEGMENT_METRIC { get; set; }
    }
}
