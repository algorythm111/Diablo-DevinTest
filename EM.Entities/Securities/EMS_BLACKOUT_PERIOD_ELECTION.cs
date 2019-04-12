using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("EMS_BLACKOUT_PERIOD_ELECTION")]
    public partial class EMS_BLACKOUT_PERIOD_ELECTION
    {
        [Key]
        [Column(Order = 0)]
        public decimal BLACKOUTPERIODID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(25)]
        public string ELECTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_BLACKOUT_PERIOD EMS_BLACKOUT_PERIOD { get; set; }
    }
}
