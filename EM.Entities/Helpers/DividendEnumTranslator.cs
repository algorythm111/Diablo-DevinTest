using System;
using EM.BusinessLogic.Dividends.Enums;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public class DividendEnumTranslator
    {
        [Trace]
        public string TranslateDividendOrDividendEquivalent(DividendOrDividendEquivalent code)
        {
            if (code == DividendOrDividendEquivalent.Dividend) return "Div";
            if (code == DividendOrDividendEquivalent.DividendEquivalent) return "DE";
            throw new ArgumentException("Cannot translate " + code + " to a Dividend enum");
        }

        [Trace]
        public DividendOrDividendEquivalent TranslateDividendOrDividendEquivalent(string code)
        {
            if (code == "Div") return DividendOrDividendEquivalent.Dividend;
            if (code == "DE") return DividendOrDividendEquivalent.DividendEquivalent;
            throw new ArgumentException("Cannot translate " + code + " to a Dividend enum");
        }

        [Trace]
        public string TranslateCalculationPrice(CalculationPrice code)
        {
            if (code == CalculationPrice.UnderlyingSharesPurchasePrice) return "1";
            if (code == CalculationPrice.FMVForPurchaseDate) return "2";
            throw new ArgumentException("Cannot translate " + code + " to a Calculation Price.");
        }

        [Trace]
        public CalculationPrice TranslateCalculationPrice(string code)
        {
            if (code == "1") return CalculationPrice.UnderlyingSharesPurchasePrice;
            if (code == "2") return CalculationPrice.FMVForPurchaseDate;
            throw new ArgumentException("Cannot translate " + code + " to a Calculation Price.");
        }

        [Trace]
        public string TranslateCalculationMethod(CalculationMethod code)
        {
            if (code == CalculationMethod.CashPerShare) return "1";
            if (code == CalculationMethod.Rate) return "2";
            throw new ArgumentException("Cannot translate " + code + " to a Calculation Price");
        }

        [Trace]
        public CalculationMethod TranslateCalculationMethod(string code)
        {
            if (code == "1") return CalculationMethod.CashPerShare;
            if (code == "2") return CalculationMethod.Rate;
            throw  new ArgumentException("Cannot translate " + code + " to a calculation method");
        }

        [Trace]
        public string TranslateDividendAppliesTo(DividendAppliesTo code)
        {
            if (code == DividendAppliesTo.Grant) return "A";
            if (code == DividendAppliesTo.Security) return "S";
            throw new ArgumentException("Cannot translate " + code + " to a Dividend applies to.");
        }

        [Trace]
        public DividendAppliesTo TranslateDividendAppliesTo(string code)
        {
            if (code == "A") return DividendAppliesTo.Grant;
            if (code == "S") return DividendAppliesTo.Security;
            throw new ArgumentException("Cannot translate " + code + " to a Dividend applies to.");
        }
    }
}
