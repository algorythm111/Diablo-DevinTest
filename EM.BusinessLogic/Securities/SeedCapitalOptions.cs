using System.Collections.Generic;

namespace EM.BusinessLogic.Securities
{
    public class SeedCapitalOptions
    {
        public IDictionary<int, string> ConversionSecurities  { get; set; }
        public IDictionary<int, string> EquityHolders         { get; set; }
        public IDictionary<int, string> GrantActionSetup      { get; set; }
        public IDictionary<int, string> GrantPackageCodes     { get; set; }
        public IList<SeedCapital>       SeedCapitalSecurities { get; set; }
        public IDictionary<int,string>  SpecialInstructions   { get; set; }
    }
}