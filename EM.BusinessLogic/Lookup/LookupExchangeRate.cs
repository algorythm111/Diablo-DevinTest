using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Lookup
{
    public class LookupExchangeRate : BaseEntity
    {
        public string CountryCode { get; set; }
        public string Country { get; set; }
        public string CurrencyDescription { get; set; }
        public LookupExchangeRateDetail Sunday { get; set; }
        public LookupExchangeRateDetail Monday { get; set; }
        public LookupExchangeRateDetail Tuesday { get; set; }
        public LookupExchangeRateDetail Wednesday { get; set; }
        public LookupExchangeRateDetail Thursday { get; set; }
        public LookupExchangeRateDetail Friday { get; set; }
        public LookupExchangeRateDetail Saturday { get; set; }
    }
}