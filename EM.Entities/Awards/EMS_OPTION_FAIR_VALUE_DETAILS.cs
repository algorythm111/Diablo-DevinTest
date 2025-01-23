using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_OPTION_FAIR_VALUE_DETAILS")]
    public partial class EMS_OPTION_FAIR_VALUE_DETAILS
    {
        public decimal GRANTID { get; set; }

        public decimal? FAIRVALUE { get; set; }

        public decimal? VOLATILITYRATE { get; set; }

        public decimal? PRICINGTERM { get; set; }

        public decimal? MARKETPRICEATGRANT { get; set; }

        public decimal? RISKFREEINTERESTRATE { get; set; }

        public decimal? DIVIDENDRATE { get; set; }
        public decimal? METRIC { get; set; }

        [StringLength(1)]
        public string DIVIDENDPERIOD { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? ASOFDATE { get; set; }

        [StringLength(1)]
        public string MATERIALMODIFICATIONSTATUS { get; set; }

        [StringLength(1)]
        public string VESTINGACCELERATED { get; set; }

        public DateTime? TRANCHEENDDATE { get; set; }

        public string ACCOUNTINGSTANDARD { get; set; }

        [Key]
        public decimal OPTFVID { get; set; }

        [StringLength(1)]
        public string ORGINALRECORD { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
    }
}
