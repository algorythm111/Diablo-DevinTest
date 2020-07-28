using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EM.Services.Models;

namespace EM.Services.Providers.CurrencyRates
{
    public class CurrencyRateResponse
    {
        public IEnumerable<CurrencyRate> Rates { get; set; }
        public Exception Error { get; set; }
    }
}