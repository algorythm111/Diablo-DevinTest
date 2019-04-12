using System.Collections.Generic;

namespace EM.BusinessLogic.Lookup
{
    public class LookupOptions
    {
        public LookupOptions()
        {
            Categories = new Dictionary<int, string>();
            Countries = new Dictionary<string, string>();
            CountryCurrenyCountries = new Dictionary<string, string>();
            LookupState = new LookupState();
            DistrictStateCountries = new Dictionary<int, string>();
            StockExchanges = new Dictionary<string, string>();
        }
        public IDictionary<int, string> Categories { get; set; }
        public IDictionary<string, string> Countries { get; set; }
        public IDictionary<string, string> CountryCurrenyCountries { get; set; }
        public LookupState LookupState { get; set; }
        public IDictionary<int, string> DistrictStateCountries { get; set; }
        public IDictionary<string, string> StockExchanges { get; set; }
    }
}