using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;
using EM.Entities.Companies;
using EM.Entities.Securities;

namespace EM.Entities.Plans
{
    [Table("EMS_PLAN")]
    public partial class EMS_PLAN
    {
        public EMS_PLAN()
        {
            EMS_AWARD = new HashSet<EMS_AWARD>();
        }

        [Key]
        public decimal EMSPLANID { get; set; }

        public decimal? SECURITYID { get; set; }

        public decimal? COMPANYID { get; set; }

        [StringLength(50)]
        public string EMSPLANNAME { get; set; }

        public DateTime? EFFECTIVEDATE { get; set; }

        public DateTime? EXPIRATIONDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        public virtual ICollection<EMS_AWARD> EMS_AWARD { get; set; }

        public virtual EMS_PSU_PLAN_PARAMETERS EMS_PSU_PLAN_PARAMETERS { get; set; }
    }
}
