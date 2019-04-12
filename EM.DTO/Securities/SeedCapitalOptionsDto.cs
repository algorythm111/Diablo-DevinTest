using System.Collections.Generic;

namespace EM.DTO.Securities
{
    public class SeedCapitalOptionsDto
    {
        public IDictionary<int, string> ConversionSecurities  { get; set; }
        public IDictionary<int, string> EquityHolders         { get; set; }
        public IDictionary<int, string> GrantActionSetup      { get; set; }
        public IDictionary<int, string> GrantPackageCodes     { get; set; }
        public IList<SeedCapitalDto>    SeedCapitalSecurities { get; set; }
        public IDictionary<int, string> SpecialInstructions   { get; set; }
    }
}