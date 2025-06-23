using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Awards
{
    [Table("EMS_CUSTOM_EXPENSING_DATES")]
    public partial class EMS_CUSTOM_EXPENSING_DATES
    {
        [Key]
        public decimal CEDID { get; set; }

        public decimal? AWARDID { get; set; }

        public decimal? GRANTID { get; set; }

        public decimal? COMPANYID { get; set; }

        public DateTime? AMORTIZATIONSTARTDATE { get; set; }

        public DateTime? AMORTIZATIONENDDATE { get; set; }

        public decimal? SHARESTOEXPENSE { get; set; }

        public decimal? FAIRVALUEPERSHARE { get; set; }

        public decimal? EVF { get; set; }
        public decimal? ESTFORFEITURERATE { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
