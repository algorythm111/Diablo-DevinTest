using System;

namespace EM.Entities.FxRates
{
    public class EmsFxRate
    {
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
