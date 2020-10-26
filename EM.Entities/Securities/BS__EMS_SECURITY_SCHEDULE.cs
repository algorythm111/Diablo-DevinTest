using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("BS__EMS_SECURITY_SCHEDULE")]
    public partial class BS__EMS_SECURITY_SCHEDULE
    {
        [Key]
        [Column(Order = 0)]
        public decimal SECURITYID { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>enum: L = Liquidation, D = Dividend, R = Redemption</remarks>

        [Key]
        [Column(Order = 1)]
        public string SCHEDULETYPE { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime STARTDATE { get; set; }

        public DateTime? EXPIRATIONDATE { get; set; }

        public decimal VALUE { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
    }
}
