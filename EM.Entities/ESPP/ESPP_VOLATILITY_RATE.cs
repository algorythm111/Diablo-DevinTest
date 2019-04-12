using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Securities;

namespace EM.Entities.ESPP
{
    [Table("ESPP_VOLATILITY_RATE")]
    public partial class ESPP_VOLATILITY_RATE
    {
        [Key]
        public decimal VOLATILITYRATEID { get; set; }

        public DateTime VOLATILITYDATE { get; set; }

        public decimal? SECURITYID { get; set; }

        public decimal? VOLATILITYRATE { get; set; }

        public decimal? EXPECTEDLIFE { get; set; }

        [StringLength(1)]
        public string ALLEXPECTEDLIVES { get; set; }

        public decimal? SAMPLEEXPECTEDLIFE { get; set; }

        public DateTime? BEGINDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? OFFERINGPERIODID { get; set; }
        public decimal? PURCHASEPERIODID { get; set; }
        public decimal? ESPPPLANID { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
        public virtual ESPP_OFFERING_PERIOD ESPP_OFFERING_PERIOD { get; set; }
        public virtual ESPP_PURCHASE_PERIOD ESPP_PURCHASE_PERIOD { get; set; }
        public virtual ESPP_PLAN ESPP_PLAN { get; set; }

    }
}
