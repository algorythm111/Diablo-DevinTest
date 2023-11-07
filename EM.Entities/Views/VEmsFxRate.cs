using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Views
{
    public class VEmsFxRate
    { 
        public decimal FxRateId { get; set; }
        public decimal CompanyId { get; set; }
        public DateTime AsOfDate { get; set; }
        [StringLength(3)]
        public string CurrencyCode { get; set; }
        [StringLength(3)]
        public string TargetCurrencyCode { get; set; }
        public decimal OpenRate { get; set; }
        public decimal CloseRate { get; set; }
        public decimal HighRate { get; set; }
        public decimal LowRate { get; set; }
        public decimal AverageRate { get; set; }
        public decimal? SpecialRate { get; set; }
        [StringLength(1)]
        public string IsOverrideRate { get; set; }
    }
}
