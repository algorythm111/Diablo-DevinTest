using System;
using EM.BusinessLogic.DomainServices.XIgnite.Models;
using static EM.BusinessLogic.Securities.StockExchange;

namespace EM.BusinessLogic.Interfaces
{
    public interface IXignite
    {
        bool IsTickerSymbolValid(string tickerSymbol, string exchangeId, ref string tickerName, ref string marketName);
        TickerExchange GetTickerExchange(string tickerSymbol, string exchangeId = null);
        bool IsISINValid(string isin, string exchangeId, ref string tickerName, ref string marketName);
        bool IsTickerISINComboValid(string tickerSymbol, string isin, string exchangeId, ref string tickerName, ref string marketName);
        string Combine(string tickerSymbol, string exchangeId);
        XigniteGlobalHistoricalQuotes GetPricesForTickerUsingV3(string tickerSymbol, DateTime beginDate, DateTime endDate);
        xiBATSRealTime.RealQuote GetRealQuote(string xigniteUsername, string xignitePassword, string tickerSymbol);
    }
}
