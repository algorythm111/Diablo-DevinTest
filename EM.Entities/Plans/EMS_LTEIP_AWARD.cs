using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_LTEIP_AWARD")]
    public partial class EMS_LTEIP_AWARD
    {
        public EMS_LTEIP_AWARD()
        {
            EMS_LTEIP_AWARD_PAYOUT = new HashSet<EMS_LTEIP_AWARD_PAYOUT>();
        }

        [Key]
        public decimal LTEIPAWARDID { get; set; }

        public decimal? LTEIPPERFPERIODID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? PERCENTINSTOCK { get; set; }

        public DateTime? AWARDDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? CASHAWARD { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? STOCKPRICE { get; set; }

        public decimal? TOTALSTOCKTAKEN { get; set; }

        public decimal? TOTALCASHTAKEN { get; set; }

        public virtual ICollection<EMS_LTEIP_AWARD_PAYOUT> EMS_LTEIP_AWARD_PAYOUT { get; set; }
    }
}
