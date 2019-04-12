using System.Collections.Generic;

namespace EM.BusinessLogic.Lookup
{
    public class ExchangeRateOptions
    {
        public ExchangeRateOptions()
        {
            CountryCurrencies = new Dictionary<string, string>();
        }

        public IDictionary<string, string> CountryCurrencies { get; set; }
    }
}