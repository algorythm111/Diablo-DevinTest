using System;
using EM.BusinessLogic.Companies.Enums;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public static class FixTickerSymbolTranslator
    {
        [Trace]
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

        [Trace]
        public static string TranslateFixTickerSymbol(FixTickerSymbol code)
        {
            if (code == FixTickerSymbol.AGX) return "AGX";
            if (code == FixTickerSymbol.STWD) return "STWD";
            throw new ArgumentException("Cannot translate " + code + " to a FixTickerSymbol string");
        }
    }
}
