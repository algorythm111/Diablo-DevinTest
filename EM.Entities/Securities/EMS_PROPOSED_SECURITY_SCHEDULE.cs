using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("EMS_PROPOSED_SECURITY_SCHEDULE")]
    public partial class EMS_PROPOSED_SECURITY_SCHEDULE
    {
        [Key]
        [Column(Order = 0)]
        public decimal PROPOSEDSECURITYID { get; set; }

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

        public virtual EMS_PROPOSED_SECURITIES EMS_PROPOSED_SECURITIES { get; set; }
    }
}
