using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Providers.CurrencyRates
{
    public class CurrencyRateResponseData
    {
        public DateTime CreateDate { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal OpenRate { get; set; }
        public decimal HighRate { get; set; }
        public decimal LowRate { get; set; }
        public decimal CloseRate { get; set; }
        public decimal AverageRate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}