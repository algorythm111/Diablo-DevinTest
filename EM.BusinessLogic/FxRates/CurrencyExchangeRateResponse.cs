using System;

namespace EM.BusinessLogic.FxRates
{
    public class CurrencyExchangeRateResponse
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public DateTime AsOfDate { get; set; }
        public string CurrencyCode { get; set; }
        public string TargetCurrencyCode { get; set; }
        public decimal OpenRate { get; set; }
        public decimal CloseRate { get; set; }
        public decimal HighRate { get; set; }
        public decimal LowRate { get; set; }
        public decimal AverageRate { get; set; }
        public decimal? SpecialRate { get; set; }
        public decimal? DefaultRate { get; set; }
        public bool IsOverrideRate { get; set; }
    }
}
