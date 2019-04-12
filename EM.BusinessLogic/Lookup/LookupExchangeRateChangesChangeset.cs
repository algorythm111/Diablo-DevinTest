using System;

namespace EM.BusinessLogic.Lookup
{
    public class LookupExchangeRateChangesChangeset
    {
        public string CountryCode { get; set; }
        public DateTime AsOf { get; set; }
        public decimal? ExchangeRate { get; set; }
    }
}