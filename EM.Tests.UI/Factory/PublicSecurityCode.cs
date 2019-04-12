using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Factory
{
    public class PublicSecurityCode
    {
        public string TickerSymbol;
        public string ISIN;

        public static PublicSecurityCode Google = new PublicSecurityCode { TickerSymbol = "GOOGL", ISIN = "US02079K3059" };
        public static PublicSecurityCode Apple = new PublicSecurityCode { TickerSymbol = "AAPL", ISIN = "US0378331005" };
        public static PublicSecurityCode Microsoft = new PublicSecurityCode { TickerSymbol = "MSFT", ISIN = "US5949181045" };
        public static PublicSecurityCode Disney = new PublicSecurityCode { TickerSymbol = "DIS", ISIN = "US2546871060" };
        public static PublicSecurityCode StarwoodPropertyTrust = new PublicSecurityCode { TickerSymbol = "STWD", ISIN = "US85571B1052" };
        public static PublicSecurityCode CambiumLearningGroup = new PublicSecurityCode { TickerSymbol = "ABCD", ISIN = "US13201A1079" };
        public static PublicSecurityCode ChicagoBoardOptionsExchange = new PublicSecurityCode { TickerSymbol = "CBOE", ISIN = "US12503M1080" };
        public static PublicSecurityCode OrientalPetroleumAndMineral = new PublicSecurityCode { TickerSymbol = "OPM", ISIN = "GB00BCDBXK43" };
        public static PublicSecurityCode DBAgriculture = new PublicSecurityCode { TickerSymbol = "DBA", ISIN = "US73936B4086" };
        public static PublicSecurityCode Intel = new PublicSecurityCode { TickerSymbol = "INTC", ISIN = "US4581401001" };
        public static PublicSecurityCode AdvantageOilAndGas = new PublicSecurityCode { TickerSymbol = "AAV", ISIN = "CA00765F1018" };
        public static PublicSecurityCode GapInc = new PublicSecurityCode { TickerSymbol = "GPS", ISIN = "US3647601083" };
        public static PublicSecurityCode SiriusXMRadio = new PublicSecurityCode { TickerSymbol = "SIRI", ISIN = "US82968B1035" };
        public static PublicSecurityCode BankOfAmerica = new PublicSecurityCode { TickerSymbol = "BAC", ISIN = "US0605051046" };
        public static PublicSecurityCode FinancialSelectSectorSpdrEtf = new PublicSecurityCode { TickerSymbol = "XLF", ISIN = "US81369Y6059" };
    }
}
