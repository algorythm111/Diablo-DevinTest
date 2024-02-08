using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Securities;

namespace EM.Entities.Accounting
{
    [Table("EMS_VOLATILITY_RATE")]
    public partial class EMS_VOLATILITY_RATE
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

        public decimal? STATISTICALVOLATILITYRATE { get; set; }

        public string ACCOUNTINGSTANDARD { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
    }
}
