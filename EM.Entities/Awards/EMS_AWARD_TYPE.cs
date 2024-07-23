using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Plans;

namespace EM.Entities.Awards
{
    [Table("EMS_AWARD_TYPE")]
    public partial class EMS_AWARD_TYPE
    {
        public EMS_AWARD_TYPE()
        {
            EMS_AWARD = new HashSet<EMS_AWARD>();
            EMS_PLAN_AWARD_TYPE = new HashSet<EMS_PLAN_AWARD_TYPE>();
            EMS_PLAN_RESERVE_FACTOR = new HashSet<EMS_PLAN_RESERVE_FACTOR>();
        }

        [Key]
        public decimal EMSAWARDTYPEID { get; set; }

        [Required]
        [StringLength(25)]
        public string EMSAWARDTYPECODE { get; set; }

        [StringLength(100)]
        public string EMSAWARDTYPEDESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(25)]
        public string SECONDARYCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string AWARDGROUPTYPECODE { get; set; }

        public virtual ICollection<EMS_AWARD> EMS_AWARD { get; set; }

        public virtual ICollection<EMS_PLAN_AWARD_TYPE> EMS_PLAN_AWARD_TYPE { get; set; }

        public virtual ICollection<EMS_PLAN_RESERVE_FACTOR> EMS_PLAN_RESERVE_FACTOR { get; set; }
        public virtual ICollection<BS__EMS_RULE_GRANT_TYPE_MAPPING> BS__EMS_RULE_GRANT_TYPE_MAPPING { get; set; }
    }
}
