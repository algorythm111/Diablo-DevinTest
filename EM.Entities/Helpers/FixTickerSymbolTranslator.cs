using System;
using EM.BusinessLogic.Companies.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class FixTickerSymbolTranslator
    {
        [Transaction]
        public static FixTickerSymbol TranslateFixTickerSymbol(string code)
        {
            switch (code.ToUpper().Trim())
            {
                case "CASH":
                case "AGX":
                    return FixTickerSymbol.AGX;
                case "ACCOUNT":
                case "STWD":
                    return FixTickerSymbol.STWD;
            }
            throw new ArgumentException("Cannot translate " + code + " to a FixTickerSymbol enum");
        }

        [Transaction]
        public static string TranslateFixTickerSymbol(FixTickerSymbol code)
        {
            if (code == FixTickerSymbol.AGX) return "AGX";
            if (code == FixTickerSymbol.STWD) return "STWD";
            throw new ArgumentException("Cannot translate " + code + " to a FixTickerSymbol string");
        }
    }
}
