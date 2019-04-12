using System;

namespace EM.DTO.Lookup
{
    public class LookupExchangeRatesDetailDTO
    {
        public DateTime AsOf { get; set; }
        public decimal? ExchangeRate { get; set; }
    }
}