using System;
using EM.BusinessLogic.Companies.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class MarketPriceTranslator
    {
        [Transaction]
        public static MarketPrice TranslateMarketPrice(string marketPrice)
        {
            if (marketPrice.ToUpper().Trim() == "Z") return MarketPrice.ShowZero;
            if (marketPrice.ToUpper().Trim() == "U") return MarketPrice.UseUnderlyingSecurity;
            if (marketPrice.ToUpper().Trim() == "S") return MarketPrice.ChooseSecurity;
            throw new ArgumentException("Cannot translate " + marketPrice + " to a MarketPrice enum");
        }

        [Transaction]
        public static string TranslateMarketPrice(MarketPrice marketPrice)
        {
            if (marketPrice == MarketPrice.ShowZero) return "Z";
            if (marketPrice == MarketPrice.UseUnderlyingSecurity) return "U";
            if (marketPrice == MarketPrice.ChooseSecurity) return "Z";
            throw new ArgumentException("Cannot translate " + marketPrice + " to a MarketPrice string");
        }
    }
}
