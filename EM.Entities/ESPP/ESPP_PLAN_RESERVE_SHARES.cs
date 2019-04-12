using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ESPP
{
    [Table("ESPP_PLAN_RESERVE_SHARES")]
    public partial class ESPP_PLAN_RESERVE_SHARES
    {
        [Key]
        [Column(Order = 0)]
        public decimal ESPPPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime RESERVEDATE { get; set; }

        public decimal? RESERVESHARES { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ESPP_PLAN ESPP_PLAN { get; set; }
    }
}
