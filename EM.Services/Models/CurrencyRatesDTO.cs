using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Models
{
    public class CurrencyRatesDTO
    {
        public IEnumerable<CurrencyRate> Data { get; set; }
    }
}