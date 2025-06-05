using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Accounting
{
    [Table("BS__EMS_VESTING_SCHED_SEGMENT")]
    public partial class BS__EMS_VESTING_SCHED_SEGMENT
    {
        public decimal VESTINGSCHEDULEID { get; set; }

        public decimal SEGMENTID { get; set; }

        public double? PERCENTVESTED { get; set; }

        [StringLength(1)]
        public string FREQUENCY { get; set; }

        public DateTime? VESTDATE { get; set; }

        public decimal? NBRUNITS { get; set; }

        public decimal? FAIRVALUE { get; set; }

        public DateTime? ASOFDATE { get; set; }

        public DateTime? TRANCHECANCDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? SHARESVESTED { get; set; }

        public decimal? EVF { get; set; }

        public decimal SHARESCANCELLED { get; set; }

        public decimal INCREMENTALSHARES { get; set; }

        public decimal PERFORMANCEFACTOR { get; set; }

        public DateTime? SEENBYPARTICIPANT { get; set; }

        public DateTime? DATEPERFORMANCEFACTORAPPLIED { get; set; }
        public DateTime? DATEPERFORMANCETRUEUPPROCESSED { get; set; }
        public decimal CASHDEU { get; set; }
        public decimal CASHDEUINTEREST { get; set; }

        [Key]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public decimal TRANCHEID { get; set; }

        public decimal? RETIREMENTELIGIBLESHARES { get; set; }

        public virtual BS__EMS_VESTING_SCHEDULE BS__EMS_VESTING_SCHEDULE { get; set; }
    }
}
