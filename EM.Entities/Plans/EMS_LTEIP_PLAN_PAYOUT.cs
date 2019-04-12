using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_LTEIP_PLAN_PAYOUT")]
    public partial class EMS_LTEIP_PLAN_PAYOUT
    {
        public EMS_LTEIP_PLAN_PAYOUT()
        {
            EMS_LTEIP_AWARD_PAYOUT = new HashSet<EMS_LTEIP_AWARD_PAYOUT>();
        }

        [Key]
        public decimal LTEIPPLANPAYOUTID { get; set; }

        public decimal? LTEIPPLANID { get; set; }

        public decimal? PAYOUTYEAR { get; set; }

        public DateTime? PAYOUTDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_LTEIP_AWARD_PAYOUT> EMS_LTEIP_AWARD_PAYOUT { get; set; }

        public virtual EMS_LTEIP_PLAN EMS_LTEIP_PLAN { get; set; }
    }
}
