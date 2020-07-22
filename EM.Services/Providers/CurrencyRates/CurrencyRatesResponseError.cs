using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Providers.CurrencyRates
{
    public class CurrencyRatesResponseError
    {
        public IEnumerable<string> Errors { get; set; }
    }
}