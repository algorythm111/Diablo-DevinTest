using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Providers.CurrencyRates
{
    public class CurrencyRateByDateRangeRequest
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Currency { get; set; }
        public string TargetCurrency { get; set; }
        public string Provider { get; set; }
    }
}