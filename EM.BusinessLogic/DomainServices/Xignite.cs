using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.xiGlobalHistoricalV3;
using NewRelic.Api.Agent;
using static EM.BusinessLogic.Securities.StockExchange;

namespace EM.BusinessLogic.DomainServices
{
    public class Xignite : IXignite
    {
        [Transaction]
        public bool IsTickerSymbolValid(string xigniteUsername, string xignitePassword, string tickerSymbol, string exchangeId, ref string tickerName, ref string marketName)
        {
            var strTickerSymbol = Combine(tickerSymbol, exchangeId);
            var objGlobalHistoricalQuoteV3
                = GetXigniteGlobalHistorical(xigniteUsername, xignitePassword).GetGlobalHistoricalQuotes(
                    strTickerSymbol,
                    "Symbol",
                    DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd"),
                    "All",
                    DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd"));

            if (objGlobalHistoricalQuoteV3 != null && objGlobalHistoricalQuoteV3.Length > 0)
            {
                if (objGlobalHistoricalQuoteV3[0] != null && objGlobalHistoricalQuoteV3[0].Outcome == OutcomeTypes.Success && objGlobalHistoricalQuoteV3[0].Security != null)
                {
                    tickerName = objGlobalHistoricalQuoteV3[0].Security.Name;
                    marketName = objGlobalHistoricalQuoteV3[0].Security.Market;
                    return true;
                }

            }
            return false;
        }

        [Transaction]
        public TickerExchange GetTickerExchange(string xigniteUsername, string xignitePassword, string tickerSymbol, string exchangeId = null)
        {
            var strTickerSymbol = Combine(tickerSymbol, exchangeId);
            var quotes =
                GetXigniteGlobalHistorical(xigniteUsername, xignitePassword).GetGlobalHistoricalQuotes(
                    strTickerSymbol,
                    "Symbol",
                    DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    "All",
                    DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

            if (quotes != null && quotes.Any())
            {
                var quote = quotes[0];
                if (quote != null && quote.Outcome == OutcomeTypes.Success && quote.Security != null)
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
        public bool IsISINValid(string xigniteUsername, string xignitePassword, string isin, string exchangeId, ref string tickerName, ref string marketName)
        {
            // Validate isin using GetGlobalLastClosingPrice
            var objGlobalHistoricalQuoteV3 =
                GetXigniteGlobalHistorical(xigniteUsername, xignitePassword).GetGlobalHistoricalQuotes(
                    isin,
                    "ISIN",
                    DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd"),
                    "None",
                    DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd"));

            if (objGlobalHistoricalQuoteV3 != null && objGlobalHistoricalQuoteV3.Length > 0)
            {
                if (objGlobalHistoricalQuoteV3[0] != null && objGlobalHistoricalQuoteV3[0].Outcome == OutcomeTypes.Success && objGlobalHistoricalQuoteV3[0].Security != null)
                {
                    tickerName = objGlobalHistoricalQuoteV3[0].Security.Name;
                    marketName = objGlobalHistoricalQuoteV3[0].Security.Market;
                    return true;
                }
            }
            return false;
        }

        [Transaction]
        public bool IsTickerISINComboValid(string xigniteUsername, string xignitePassword, string tickerSymbol, string isin, string exchangeId, ref string tickerName, ref string marketName)
        {
            // Validate ticker using GetGlobalLastClosingPrice
            var objGlobalHistoricalQuoteV3 =
                GetXigniteGlobalHistorical(xigniteUsername, xignitePassword).GetGlobalHistoricalQuotes(
                    isin,
                    "ISIN",
                    DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd"),
                    "None",
                    DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd"));

            if (objGlobalHistoricalQuoteV3 != null && objGlobalHistoricalQuoteV3.Length > 0)
            {
                if (objGlobalHistoricalQuoteV3[0] != null && objGlobalHistoricalQuoteV3[0].Outcome == OutcomeTypes.Success && objGlobalHistoricalQuoteV3[0].Security != null)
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
        public GlobalHistoricalQuotes GetPricesForTickerUsingV3(string xigniteUsername,
            string xignitePassword, string tickerSymbol, DateTime beginDate, DateTime endDate)
        {
            var globalHistoricalQuotes =
                GetXigniteGlobalHistorical(xigniteUsername, xignitePassword).GetGlobalHistoricalQuotesRange(
                    tickerSymbol,
                    "Symbol",
                    "",
                    "All",
                    beginDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    endDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

            return globalHistoricalQuotes;
        }

        [Transaction]
        public xiBATSRealTime.RealQuote GetRealQuote(string xigniteUsername, string xignitePassword, string tickerSymbol)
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
                GetXigniteGlobalHistorical(xigniteUsername, xignitePassword).GetGlobalHistoricalQuotes(
                    symbols,
                    "Symbol",
                    DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd"),
                    "All",
                    DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd"));

            List<StockExchange.TickerExchange> resultList = new List<StockExchange.TickerExchange>();
            if (objGlobalHistoricalQuoteV3 != null)
            {
                foreach (var quote in objGlobalHistoricalQuoteV3)
                {
                    if (quote != null && quote.Outcome == OutcomeTypes.Success && quote.Security != null)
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

        private XigniteGlobalHistorical GetXigniteGlobalHistorical(string xigniteUsername, string xignitePassword)
        {
            return new XigniteGlobalHistorical
            {
                HeaderValue = new Header
                {
                    Username = xigniteUsername,
                    Password = xignitePassword
                }
            };
        }
    }
}
