using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Securities;

namespace EM.Entities.Plans
{
    [Table("EMS_LTEIP_AWARD_PAYOUT")]
    public partial class EMS_LTEIP_AWARD_PAYOUT
    {
        [Key]
        public decimal LTEIPAWARDPAYOUTID { get; set; }

        public decimal? LTEIPAWARDID { get; set; }

        public decimal? LTEIPPLANPAYOUTID { get; set; }

        public decimal? SECURITYISSUEID { get; set; }

        public DateTime? DATESTOCKISSUED { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? SHARESAWARDED { get; set; }

        public decimal? CASHTAKEN { get; set; }

        public virtual BS__EMS_SECURITY_ISSUE BS__EMS_SECURITY_ISSUE { get; set; }

        public virtual EMS_LTEIP_AWARD EMS_LTEIP_AWARD { get; set; }

        public virtual EMS_LTEIP_PLAN_PAYOUT EMS_LTEIP_PLAN_PAYOUT { get; set; }
    }
}
