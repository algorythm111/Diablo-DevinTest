using System;

namespace EM.DTO.Lookup
{
    public class LookupExchangeRateChangesChangesetDTO
    {
        public string CountryCode { get; set; }
        public DateTime AsOf { get; set; }
        public decimal? ExchangeRate { get; set; }
    }
}