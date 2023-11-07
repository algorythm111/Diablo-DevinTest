using EM.Entities.Companies;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.FxRates
{

    [Table("EMS_FXRATE_OVERRIDE")]
    public class EmsFxRateOverride
    {
        [Key]
        public decimal FxRateOverrideId { get; set; }

        [ForeignKey("BS__EMS_COMPANY")]
        public decimal CompanyId { get; set; }

        public DateTime AsOfDate { get; set; }

        public string CurrencyCode { get; set; }

        public string TargetCurrencyCode { get; set; }

        public decimal? OpenRate { get; set; }

        public decimal? CloseRate { get; set; }

        public decimal? HighRate { get; set; }

        public decimal? LowRate { get; set; }

        public decimal? AverageRate { get; set; }

        public decimal? SpecialRate { get; set; }

        public string Remark { get; set; }

        public DateTime? LastModDateTime { get; set; }

        public decimal? LastModUserId { get; set; }
        public decimal? LastModRoleId { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
