using System.Collections.Generic;

namespace EM.DTO.Lookup
{
    public class ExchangeRateOptionsDTO
    {
        public ExchangeRateOptionsDTO()
        {
            CountryCurrencies = new Dictionary<string, string>();
        }

        public IDictionary<string, string> CountryCurrencies { get; set; }
    }
}