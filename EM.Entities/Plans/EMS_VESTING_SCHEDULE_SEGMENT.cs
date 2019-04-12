using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("EMS_VESTING_SCHEDULE_SEGMENT")]
    public partial class EMS_VESTING_SCHEDULE_SEGMENT
    {
        [Key]
        [Column(Order = 0)]
        public decimal EMSVESTINGSCHEDULEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal SEGMENTID { get; set; }

        public decimal? PERCENTVESTED { get; set; }

        [StringLength(1)]
        public string FREQUENCY { get; set; }

        public decimal? NBRUNITS { get; set; }

        public DateTime? VESTDATE { get; set; }

        public decimal? FAIRVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_VESTING_SCHEDULE EMS_VESTING_SCHEDULE { get; set; }
    }
}
