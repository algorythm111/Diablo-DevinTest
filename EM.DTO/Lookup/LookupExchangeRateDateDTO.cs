using System;
using System.Collections.Generic;

namespace EM.DTO.Lookup
{
    public class LookupExchangeRateDateDTO
    {
        public string DisplayAsOf { get; set; }
        public List<DateTime> DateRange { get; set; }
        public List<LookupExchangeRateDTO> ExchangeRates { get; set; }
    }
}