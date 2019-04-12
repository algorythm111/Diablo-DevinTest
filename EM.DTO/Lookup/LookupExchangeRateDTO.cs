namespace EM.DTO.Lookup
{
    public class LookupExchangeRateDTO
    {
        public string CountryCode { get; set; }
        public string Country { get; set; }
        public string CurrencyDescription { get; set; }
        public LookupExchangeRatesDetailDTO Sunday { get; set; }
        public LookupExchangeRatesDetailDTO Monday { get; set; }
        public LookupExchangeRatesDetailDTO Tuesday { get; set; }
        public LookupExchangeRatesDetailDTO Wednesday { get; set; }
        public LookupExchangeRatesDetailDTO Thursday { get; set; }
        public LookupExchangeRatesDetailDTO Friday { get; set; }
        public LookupExchangeRatesDetailDTO Saturday { get; set; }
    }
}