using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_FVO_FROM_AWARDS_FILE")]
    public partial class EMS_FVO_FROM_AWARDS_FILE
    {
        public decimal GRANTID { get; set; }

        public decimal? FAIRVALUE { get; set; }

        public decimal? VOLATILITYRATE { get; set; }

        public decimal? PRICINGTERM { get; set; }

        public decimal? MARKETPRICEATGRANT { get; set; }

        public decimal? RISKFREEINTERESTRATE { get; set; }

        public decimal? DIVIDENDRATE { get; set; }

        [StringLength(1)]
        public string DIVIDENDPERIOD { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? ASOFDATE { get; set; }

        [Key]
        public decimal OPTFVID { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
    }
}
