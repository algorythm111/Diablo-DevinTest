using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.FxRates
{
    [Table("EMS_FX_RATE")]
    public class EmsFxRate
    {
        [Key]
        public decimal FxRateId { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime AsOfDate { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string CurrencyCode { get; set; }

        public string TargetCurrencyCode { get; set; }

        public decimal OpenRate { get; set; }

        public decimal HighRate { get; set; }

        public decimal LowRate { get; set; }

        public decimal CloseRate { get; set; }

        public decimal AverageRate { get; set; }

        public decimal Provider { get; set; }
    }
}
