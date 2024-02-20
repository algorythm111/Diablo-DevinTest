using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EM.BusinessLogic.DomainServices.XIgnite.Models;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.xiBATSRealTime;
using NewRelic.Api.Agent;
using static EM.BusinessLogic.Securities.StockExchange;

namespace EM.BusinessLogic.DomainServices.XIgnite
{
    public class Xignite : IXignite
    {
        private readonly IXigniteClient _xigniteClient;

        public Xignite(IXigniteClient xigniteClient)
        {
            _xigniteClient = xigniteClient;
        }

        [Transaction]
        public bool IsTickerSymbolValid(string tickerSymbol, string exchangeId, ref string tickerName, ref string marketName)
        {
            var strTickerSymbol = Combine(tickerSymbol, exchangeId);

            var objGlobalHistoricalQuoteV3 = _xigniteClient.GetGlobalHistoricalQuotes(
                    strTickerSymbol,
                    XigniteIdentifierType.Symbol,
                    DateTime.Now.Date.AddDays(-1),
                    XigniteAdjustmentMethod.All,
                    DateTime.Now.Date.AddDays(-1))
                .Result;

            if (objGlobalHistoricalQuoteV3 != null && objGlobalHistoricalQuoteV3.Length > 0)
            {
                if (objGlobalHistoricalQuoteV3[0] != null && objGlobalHistoricalQuoteV3[0].Outcome == XigniteOutcome.Success && objGlobalHistoricalQuoteV3[0].Security != null)
                {
                    tickerName = objGlobalHistoricalQuoteV3[0].Security.Name;
                    marketName = objGlobalHistoricalQuoteV3[0].Security.Market;
                    return true;
                }

            }
            return false;
        }

        [Transaction]
        public TickerExchange GetTickerExchange(string tickerSymbol, string exchangeId = null)
        {
            var strTickerSymbol = Combine(tickerSymbol, exchangeId);
            var quotes =
                _xigniteClient.GetGlobalHistoricalQuotes(
                        strTickerSymbol,
                        XigniteIdentifierType.Symbol,
                        DateTime.Now.Date.AddDays(-1),
                        XigniteAdjustmentMethod.All,
                        DateTime.Now.Date.AddDays(-1))
                    .Result;

            if (quotes != null && quotes.Any())
            {
                var quote = quotes[0];
                if (quote != null && quote.Outcome == XigniteOutcome.Success && quote.Security != null)
                {
                    return new TickerExchange()
                    {
                        ExchangeName = quote.Security.Market,
                        SecurityName = quote.Security.Name,
                        TickerSymbol = quote.Security.Symbol,
                        XIExchangeID = quote.Security.MarketIdentificationCode,
                    };
                }
            }

            return null;
        }

        [Transaction]
        public bool IsISINValid(string isin, string exchangeId, ref string tickerName, ref string marketName)
        {
            return true; // TODO although the below validation works fine as of Dec 7, 2023, we are short-circuiting it to prevent potential failures until Xignite license is upgraded.

            // Validate isin using GetGlobalLastClosingPrice
            var objGlobalHistoricalQuoteV3 =
                _xigniteClient.GetGlobalHistoricalQuotes(
                        isin,
                        XigniteIdentifierType.ISIN,
                        DateTime.Now.Date.AddDays(-1),
                        XigniteAdjustmentMethod.None,
                        DateTime.Now.Date.AddDays(-1))
                    .Result;

            if (objGlobalHistoricalQuoteV3 != null && objGlobalHistoricalQuoteV3.Length > 0)
            {
                if (objGlobalHistoricalQuoteV3[0] != null && objGlobalHistoricalQuoteV3[0].Outcome == XigniteOutcome.Success && objGlobalHistoricalQuoteV3[0].Security != null)
                {
                    tickerName = objGlobalHistoricalQuoteV3[0].Security.Name;
                    marketName = objGlobalHistoricalQuoteV3[0].Security.Market;
                    return true;
                }
            }
            return false;
        }

        [Transaction]
        public bool IsTickerISINComboValid(string tickerSymbol, string isin, string exchangeId, ref string tickerName, ref string marketName)
        {
            return true; // TODO fix Ticker/ISIN validation and remove

            // Validate ticker using GetGlobalLastClosingPrice
            var objGlobalHistoricalQuoteV3 =
                _xigniteClient.GetGlobalHistoricalQuotes(
                        isin,
                        XigniteIdentifierType.ISIN,
                        DateTime.Now.Date.AddDays(-1),
                        XigniteAdjustmentMethod.None,
                        DateTime.Now.Date.AddDays(-1))
                    .Result;

            if (objGlobalHistoricalQuoteV3 != null && objGlobalHistoricalQuoteV3.Length > 0)
            {
                if (objGlobalHistoricalQuoteV3[0] != null && objGlobalHistoricalQuoteV3[0].Outcome == XigniteOutcome.Success && objGlobalHistoricalQuoteV3[0].Security != null)
                {
                    tickerName = objGlobalHistoricalQuoteV3[0].Security.Name;
                    marketName = objGlobalHistoricalQuoteV3[0].Security.Market;

                    if (objGlobalHistoricalQuoteV3[0].Security.ISIN == isin && objGlobalHistoricalQuoteV3[0].Security.Symbol == tickerSymbol)
                        return true;
                }
            }
            return false;
        }

        [Transaction]
        public string Combine(string tickerSymbol, string exchangeId)
        {
            string symbol = tickerSymbol.Trim();
            if (!string.IsNullOrWhiteSpace(exchangeId))
            {
                var index = symbol.IndexOf('.');
                if (index > -1)
                {
                    symbol = symbol.Substring(0, index);
                }
                symbol += '.' + exchangeId.Trim();
            }
            return symbol.ToUpper();
        }

        [Transaction]
        public XigniteGlobalHistoricalQuotes GetPricesForTickerUsingV3(string tickerSymbol, DateTime beginDate, DateTime endDate)
        {
            var globalHistoricalQuotes =
                _xigniteClient.GetGlobalHistoricalQuotesRange(
                    tickerSymbol,
                    XigniteIdentifierType.Symbol,
                    null,
                    XigniteAdjustmentMethod.All,
                    beginDate,
                    endDate).Result;

            return globalHistoricalQuotes;
        }

        [Transaction]
        public RealQuote GetRealQuote(string xigniteUsername, string xignitePassword, string tickerSymbol)
        {
            var header = new xiBATSRealTime.Header
            {
                Username = xigniteUsername,
                Password = xignitePassword
            };

            var rtQuote = new xiBATSRealTime.XigniteBATSRealTime { HeaderValue = header };
            return rtQuote.GetRealQuote(tickerSymbol);
        }

        [Transaction]
        public bool ValidateTickerSymbols(string xigniteUsername, string xignitePassword, ref List<StockExchange.TickerExchange> tickerSymbols)
        {
            var symbols = string.Empty;
            var separator = string.Empty;
            foreach (var item in tickerSymbols)
            {
                symbols += separator;
                symbols += Combine(item.TickerSymbol, item.XIExchangeID);
                separator = ",";
            }

            //  Validate ticker using GetGlobalLastClosingPrice
            var objGlobalHistoricalQuoteV3 =
                _xigniteClient.GetGlobalHistoricalQuotes(
                        symbols,
                        XigniteIdentifierType.Symbol,
                        DateTime.Now.Date.AddDays(-1),
                        XigniteAdjustmentMethod.All,
                        DateTime.Now.Date.AddDays(-1))
                    .Result;

            List<StockExchange.TickerExchange> resultList = new List<StockExchange.TickerExchange>();
            if (objGlobalHistoricalQuoteV3 != null)
            {
                foreach (var quote in objGlobalHistoricalQuoteV3)
                {
                    if (quote != null && quote.Outcome == XigniteOutcome.Success && quote.Security != null)
                    {
                        foreach (var item in tickerSymbols)
                        {
                            if ((Combine(item.TickerSymbol, item.XIExchangeID) == quote.Security.Symbol))
                            {
                                resultList.Add(item);
                                break;
                            }
                        }
                    }
                }
            }

            tickerSymbols = resultList;
            return resultList.Count > 0;
        }
    }
}
