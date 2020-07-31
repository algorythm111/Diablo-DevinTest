using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Providers.CurrencyRates
{
    public class CurrencyRateByDateRangeResponse
    {
        public CurrencyRateResponseData[] Data { get; set; }
        public string Currency { get; set; }
        public string TargetCurrency { get; set; }
        public string Provider { get; set; }
    }
}