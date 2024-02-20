using System.Collections.Generic;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Companies.Validation;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Companies
{
    public class CompanyOptions : IFuncClass
    {
        public CompanyOptions()
        {
            DateFormats = new Dictionary<int, string>();
            TransferAgents = new Dictionary<int, string>();
            States = new Dictionary<string, string>();
            StatesOfIncorporation = new Dictionary<int, string>();
            CountriesOfIncorporation = new Dictionary<string, string>();
            Currencies = new Dictionary<string, string>();
            FMVBasis = new Dictionary<int, string>();
            PriceDays = new Dictionary<int, string>();
            ExchangeClosedRules = new Dictionary<int, string>();
            FixTickers = new Dictionary<string, string>();
            ParticipantTaxLocations = new Dictionary<string, string>();
            CompanyBrokers = new List<CompanyBrokerSettings>();
            PossibleBrokers = new Dictionary<int, string>();
            ExerciseRule = new Dictionary<string, string>();
            PossibleMinPriceIncrement = new Dictionary<string, string>();
            StcBufferAmountValues = CompanyBrokerSettingsValidator.ValidStcBufferAmountValues;
        }

        //company
        public Dictionary<int, string> DateFormats { get; set; }
        public Dictionary<int, string> TransferAgents { get; set; }
        public Dictionary<string, string> States { get; set; }
        public Dictionary<int, string> StatesOfIncorporation { get; set; }
        public Dictionary<string, string> CountriesOfIncorporation { get; set; }
        public Dictionary<string, string> Currencies { get; set; }
        public IDictionary<string, string> CurrencySymbols { get; set; } = new Dictionary<string, string>();
        public ISet<string> CurrencySymbolsInUse { get; set; } = new HashSet<string>();
        public string MultiCurrencyMessage { get; set; }
        public IList<CurrencyInfo> ExchangeCurrencies { get; set; } = new List<CurrencyInfo>();
        
        //executivecompdisclosureinfo
        public Dictionary<int, string> FMVBasis { get; set; }
        public Dictionary<int, string> PriceDays { get; set; }
        public Dictionary<int, string> ExchangeClosedRules { get; set; }
        
        //fixtickers
        public Dictionary<string, string> FixTickers { get; set; }
        public Dictionary<string, string> ParticipantTaxLocations { get; set; }
        
        //brokers
        public List<CompanyBrokerSettings> CompanyBrokers { get; set; }
        public Dictionary<int, string> PossibleBrokers { get; set; }
        public Dictionary<string, string> ExerciseRule { get; set; }
        public bool HasSeedCapital { get; set; }
        public Dictionary<string, string> PossibleMinPriceIncrement { get; set; }
        public int[] StcBufferAmountValues { get; }
    }
}
