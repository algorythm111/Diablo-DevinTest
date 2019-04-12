using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Securities;

namespace EM.Entities.Accounting
{
    [Table("BS__EMS_VOLATILITY")]
    public partial class BS__EMS_VOLATILITY
    {
        [Key]
        [Column(Order = 0)]
        public decimal SECURITYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime VOLATILITYDATE { get; set; }

        public decimal VOLATILITYRATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
    }
}
