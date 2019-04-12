using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Accounting
{
    [Table("BS__EMS_VESTING_SCHEDULE")]
    public partial class BS__EMS_VESTING_SCHEDULE
    {
        public BS__EMS_VESTING_SCHEDULE()
        {
            BS__EMS_VESTING_SCHED_SEGMENT = new HashSet<BS__EMS_VESTING_SCHED_SEGMENT>();
        }

        [Key]
        [Column(Order = 0)]
        public decimal VESTINGSCHEDULEID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal? VESTINGYEARS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        [StringLength(1)]
        public string STATUS { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<BS__EMS_VESTING_SCHED_SEGMENT> BS__EMS_VESTING_SCHED_SEGMENT { get; set; }
    }
}
