using EM.Entities.Companies;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.FxRates
{
    public class EMS_FXRATE_OVERRIDE
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal FXRATEOVERRIDEID { get; set; }

        public decimal COMPANYID { get; set; }

        public DateTime ASOFDATE { get; set; }

        [StringLength(3)]
        public string CURRENCYCODE { get; set; }

        [StringLength(3)]
        public string TARGETCURRENCYCODE { get; set; }

        public decimal? OPENRATE { get; set; }
        public decimal? CLOSERATE { get; set; }
        public decimal? HIGHRATE { get; set; }
        public decimal? LOWRATE { get; set; }
        public decimal? AVERAGERATE { get; set; }
        public decimal? SPECIALRATE { get; set; }

        [StringLength(40)]
        public string REMARK { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }
        public int LASTMODUSERID { get; set; }
        public int LASTMODROLEID { get; set; }
        
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}