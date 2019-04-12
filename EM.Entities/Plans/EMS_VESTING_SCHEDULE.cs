using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;
using EM.Entities.Companies;

namespace EM.Entities.Plans
{
    [Table("EMS_VESTING_SCHEDULE")]
    public partial class EMS_VESTING_SCHEDULE
    {
        public EMS_VESTING_SCHEDULE()
        {
            EMS_VESTING_SCHEDULE_SEGMENT = new HashSet<EMS_VESTING_SCHEDULE_SEGMENT>();
        }

        [Key]
        public decimal EMSVESTINGSCHEDULEID { get; set; }

        public decimal? VESTINGYEARS { get; set; }

        public decimal? COMPANYID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal? EMSAWARDID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_AWARD EMS_AWARD { get; set; }

        public virtual ICollection<EMS_VESTING_SCHEDULE_SEGMENT> EMS_VESTING_SCHEDULE_SEGMENT { get; set; }
    }
}
