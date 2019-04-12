using System.Runtime.CompilerServices;
using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Companies
{
    public class ExecutiveCompDisclosureInfo
    {
        public string EXECCOMPDISCLOSUREGAINPRICE
        {
            get
            {
                return this.UseTaxableGainFMVFromTransaction ? "T" : "M";
            }
        }

        public bool UseTaxableGainFMVFromTransaction { get; set; }
        public bool UseMarketPrice { get; set; }

        public FMVBasis? FMVBasis { get; set; }
        public PriceDay? PriceDay { get; set; }
        public ExchangeClosedRule? ExchangeClosedRule { get; set; }

        public ExecutiveCompDisclosureInfo()
        {
            
        }

        public ExecutiveCompDisclosureInfo(bool useTaxableGainFMVFromTransactio,bool useMarketPrice,FMVBasis? fmvBasis,PriceDay? priceDay, ExchangeClosedRule? exchangeClosedRule)
        {
            this.UseTaxableGainFMVFromTransaction = UseTaxableGainFMVFromTransaction;
            this.UseMarketPrice = useMarketPrice;
            this.FMVBasis= fmvBasis;
            this.PriceDay= priceDay;
            this.ExchangeClosedRule = exchangeClosedRule;
        }
        
    }
}
