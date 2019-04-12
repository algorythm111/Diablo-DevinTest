using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_LTEIP_PERF_PERIOD")]
    public partial class EMS_LTEIP_PERF_PERIOD
    {
        [Key]
        public decimal LTEIPPERFPERIODID { get; set; }

        public decimal? LTEIPPLANID { get; set; }

        public decimal? PERFPERIODNUMBER { get; set; }

        public decimal? PERIODSTARTYEAR { get; set; }

        public decimal? PERIODENDYEAR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_LTEIP_PLAN EMS_LTEIP_PLAN { get; set; }
    }
}
