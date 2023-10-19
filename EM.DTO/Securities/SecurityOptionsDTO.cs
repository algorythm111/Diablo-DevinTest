using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Securities
{
    public class SecurityOptionsDTO
    {
        public Dictionary<int, string> ConversionSecurities { get; set; }
        public Dictionary<string, string> SecurityTypes { get; set; }
        public Dictionary<string, string> StockExchanges { get; set; }
        public Dictionary<int, string> Departments { get; set; }
        public Dictionary<int, string> Titles { get; set; }
        public Dictionary<int, string> Branches { get; set; }
        public Dictionary<int, string> Sections { get; set; }
        public Dictionary<int, string> ExperienceGroups { get; set; }
        public Dictionary<string, string> DividendsPaidUponTypes { get; set; }
        public Dictionary<string, string> DividendsAccrualFrequencyTypes { get; set; }
        public Dictionary<string, string> StockExchangeCurrencies { get; set; }
        
    }
}
