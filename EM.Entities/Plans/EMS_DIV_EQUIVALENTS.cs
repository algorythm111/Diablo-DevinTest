using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;

namespace EM.Entities.Plans
{
    [Table("EMS_DIV_EQUIVALENTS")]
    public partial class EMS_DIV_EQUIVALENTS
    {
        public EMS_DIV_EQUIVALENTS()
        {
            EMS_DEU_CANCELLATION = new HashSet<EMS_DEU_CANCELLATION>();
        }

        public decimal RSAWARDID { get; set; }

        [Key]
        public decimal DIVEQUIVALENTSID { get; set; }

        public DateTime? DIVDATE { get; set; }

        public decimal? FMV { get; set; }

        public decimal? DIVIDEND { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? DIVRATE { get; set; }

        public DateTime? CALCULATIONDATE { get; set; }

        public decimal? CALCULATIONUSERID { get; set; }

        public decimal DIVEQUIVPAYMENTID { get; set; }

        public decimal? UNVESTEDUNITS { get; set; }

        [Required]
        [StringLength(3)]
        public string DECANCELLED { get; set; }

        public decimal? DESEQUENCENUMBER { get; set; }

        public decimal? NRSHARES { get; set; }

        public decimal? VESTINGSCHEDULEID { get; set; }

        public decimal? RESIDUALAMOUNT { get; set; }

        public decimal? PREVIOUSRESIDUALAMOUNT { get; set; }

        public decimal? RESIDUALSHARE { get; set; }

        public decimal? RESIDUALADJUSTEDDIVEQSID { get; set; }

        [StringLength(1)]
        public string ISINPREVIEW { get; set; }

        public virtual ICollection<EMS_DEU_CANCELLATION> EMS_DEU_CANCELLATION { get; set; }

        public virtual EMS_DIV_EQUIV_PAYMENT EMS_DIV_EQUIV_PAYMENT { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
