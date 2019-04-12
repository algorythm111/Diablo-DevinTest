using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Accounting;

namespace EM.Entities.Plans
{
    [Table("EMS_PERF_SCHEDULE_2_PLAN")]
    public partial class EMS_PERF_SCHEDULE_2_PLAN
    {
        [Key]
        [Column(Order = 0)]
        public decimal PERFSCHEDULEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal STOCKOPTIONPLANID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }

        public virtual EMS_PERF_SCHEDULE EMS_PERF_SCHEDULE { get; set; }
    }
}
