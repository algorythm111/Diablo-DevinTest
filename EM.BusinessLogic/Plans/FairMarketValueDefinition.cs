using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Plans
{
    public class FairMarketValueDefinition 
    {
        public FairMarketValueType FairMarketValueType { get; set; }
        public FMVBasis Basis { get; set; }
        public PriceDay PriceDay { get; set; }
        public ExchangeClosedRule ExchangeClosedRule { get; set; }

        public FairMarketValueDefinition()
        {
            FairMarketValueType = new FairMarketValueType();
        }
    }
}
