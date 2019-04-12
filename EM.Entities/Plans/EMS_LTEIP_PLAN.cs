using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Securities;

namespace EM.Entities.Plans
{
    [Table("EMS_LTEIP_PLAN")]
    public partial class EMS_LTEIP_PLAN
    {
        public EMS_LTEIP_PLAN()
        {
            EMS_LTEIP_PERF_PERIOD = new HashSet<EMS_LTEIP_PERF_PERIOD>();
            EMS_LTEIP_PLAN_PAYOUT = new HashSet<EMS_LTEIP_PLAN_PAYOUT>();
        }

        [Key]
        public decimal LTEIPPLANID { get; set; }

        public decimal? PLANNUMBER { get; set; }

        public decimal? SECURITYID { get; set; }

        [StringLength(100)]
        public string PLANNAME { get; set; }

        public DateTime? DATECREATED { get; set; }

        public decimal? PERFORMANCEPERIODYEARS { get; set; }

        public decimal? PAYOUTPERIODYEARS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        public virtual ICollection<EMS_LTEIP_PERF_PERIOD> EMS_LTEIP_PERF_PERIOD { get; set; }

        public virtual ICollection<EMS_LTEIP_PLAN_PAYOUT> EMS_LTEIP_PLAN_PAYOUT { get; set; }
    }
}
