using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Securities;
using EM.Entities.Taxes;

namespace EM.Entities.Awards
{
    [Table("EMS_RSU_DEFERRAL")]
    public partial class EMS_RSU_DEFERRAL
    {
        public EMS_RSU_DEFERRAL()
        {
            EMS_RS_TAXABLE_EVENT = new HashSet<EMS_RS_TAXABLE_EVENT>();
        }

        [Key]
        public decimal RSUDEFERRALID { get; set; }

        public decimal? RSAWARDID { get; set; }

        public decimal? SHARESDEFERRED { get; set; }

        public decimal? SECURITYISSUEID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? DEFERREDDATE { get; set; }

        public decimal? DESHARESDEFERRED { get; set; }

        public virtual BS__EMS_SECURITY_ISSUE BS__EMS_SECURITY_ISSUE { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }

        public virtual ICollection<EMS_RS_TAXABLE_EVENT> EMS_RS_TAXABLE_EVENT { get; set; }
    }
}
