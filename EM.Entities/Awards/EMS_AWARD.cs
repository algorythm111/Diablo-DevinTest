using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Plans;

namespace EM.Entities.Awards
{
    [Table("EMS_AWARD")]
    public partial class EMS_AWARD
    {
        public EMS_AWARD()
        {
            EMS_TRANSACTION = new HashSet<EMS_TRANSACTION>();
            EMS_VESTING_SCHEDULE = new HashSet<EMS_VESTING_SCHEDULE>();
        }

        [Key]
        public decimal EMSAWARDID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? EMSAWARDTYPEID { get; set; }

        public decimal? EMSPLANID { get; set; }

        public DateTime? EMSAWARDDATE { get; set; }

        public decimal? SHARESAWARDED { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_AWARD_TYPE EMS_AWARD_TYPE { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual EMS_PLAN EMS_PLAN { get; set; }

        public virtual ICollection<EMS_TRANSACTION> EMS_TRANSACTION { get; set; }

        public virtual ICollection<EMS_VESTING_SCHEDULE> EMS_VESTING_SCHEDULE { get; set; }
    }
}
