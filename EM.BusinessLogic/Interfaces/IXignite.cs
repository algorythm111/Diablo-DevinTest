using System;
using System.Collections.Generic;
using EM.BusinessLogic.Securities;

namespace EM.BusinessLogic.Interfaces
{
    public interface IXignite
    {
        bool IsTickerSymbolValid(string xigniteUsername, string xignitePassword, string tickerSymbol, string exchangeId, ref string tickerName, ref string marketName);
        bool IsISINValid(string xigniteUsername, string xignitePassword, string isin, string exchangeId, ref string tickerName, ref string marketName);
        bool IsTickerISINComboValid(string xigniteUsername, string xignitePassword, string tickerSymbol, string isin, string exchangeId, ref string tickerName, ref string marketName);
        string Combine(string tickerSymbol, string exchangeId);
        xiGlobalHistoricalV3.GlobalHistoricalQuotes GetPricesForTickerUsingV3(string xigniteUsername, string xignitePassword, string tickerSymbol, DateTime beginDate, DateTime endDate);
        xiBATSRealTime.RealQuote GetRealQuote(string xigniteUsername, string xignitePassword, string tickerSymbol);
    }
}
