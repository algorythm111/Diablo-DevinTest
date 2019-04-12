using System.Collections.Generic;

namespace EM.DTO.Lookup
{
    public class LookupOptionsDTO
    {
        public LookupOptionsDTO()
        {
            Categories = new Dictionary<int, string>();
            Countries = new Dictionary<string, string>();
            CountryCurrenyCountries = new Dictionary<string, string>();
            LookupState = new LookupStateDTO();
            DistrictStateCountries = new Dictionary<int, string>();
            StockExchanges = new Dictionary<string, string>();
        }
        public IDictionary<int, string> Categories { get; set; }
        public IDictionary<string, string> Countries { get; set; }
        public IDictionary<string, string> CountryCurrenyCountries { get; set; }
        public LookupStateDTO LookupState { get; set; }
        public IDictionary<int, string> DistrictStateCountries { get; set; }
        public IDictionary<string, string> StockExchanges { get; set; }
    }
}