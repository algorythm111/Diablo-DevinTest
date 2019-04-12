namespace EM.DTO.Plans
{
    public class FairMarketValueDefinitionDTO
    {
        public FairMarketValueTypeDTO FairMarketValueType { get; set; }
        public string Basis { get; set; } // enum
        public string PriceDay { get; set; } // enum
        public string ExchangeClosedRule { get; set; } // enum
    }
}
