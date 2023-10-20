using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using EM.BusinessLogic.DomainServices.XIgnite.Models;
using EM.BusinessLogic.Interfaces;
using Microsoft.Extensions.Logging;

namespace EM.BusinessLogic.DomainServices.XIgnite
{
    public class XigniteClient : IXigniteClient
    {
        private const string QueryDateFormat = "MM/dd/yyyy";

        private readonly HttpClient _client;
        private readonly string _token;
        private readonly ILogger<XigniteClient> _logger;

        public XigniteClient(HttpClient client, XigniteConfiguration configuration, ILogger<XigniteClient> logger)
        {
            _client = client;
            _client.BaseAddress = new Uri(configuration.GlobalHistoricalBaseUrl);
            _token = configuration.Token;
            _logger = logger;
        }

        public async Task<XigniteGlobalHistoricalQuote[]> GetGlobalHistoricalQuotes(
            string identifiers, XigniteIdentifierType identifierType, DateTime identifierAsOfDate, XigniteAdjustmentMethod adjustmentMethod, DateTime asOfDate)
        {
            var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);

            queryString.Add("Identifiers", identifiers);
            queryString.Add("IdentifierType", identifierType.ToString());
            queryString.Add("IdentifierAsOfDate", identifierAsOfDate.ToString(QueryDateFormat, CultureInfo.InvariantCulture));
            queryString.Add("AdjustmentMethod", adjustmentMethod.ToString());
            queryString.Add("AsOfDate", asOfDate.ToString(QueryDateFormat, CultureInfo.InvariantCulture));
            queryString.Add("_token", _token);

            var response = await _client.GetAsync($"GetGlobalHistoricalQuotes?{queryString}").ConfigureAwait(false);
        
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsAsync<XigniteGlobalHistoricalQuote[]>().ConfigureAwait(false);
            _logger.LogDebug("GetGlobalHistoricalQuotes({Identifiers}) returned {QuoteCount} quotes", identifiers, result.Length);

            return result;
        }

        public async Task<XigniteGlobalHistoricalQuotes> GetGlobalHistoricalQuotesRange(
            string tickerSymbol, XigniteIdentifierType symbol, DateTime? identifierAsOfDate, XigniteAdjustmentMethod adjustmentMethod, DateTime beginDate, DateTime endDate)
        {
            var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);

            queryString.Add("Identifier", tickerSymbol);
            queryString.Add("IdentifierType", symbol.ToString());
            queryString.Add("IdentifierAsOfDate", identifierAsOfDate?.ToString(QueryDateFormat, CultureInfo.InvariantCulture));
            queryString.Add("AdjustmentMethod", adjustmentMethod.ToString());
            queryString.Add("StartDate", beginDate.ToString(QueryDateFormat, CultureInfo.InvariantCulture));
            queryString.Add("EndDate", endDate.ToString(QueryDateFormat, CultureInfo.InvariantCulture));
            queryString.Add("_token", _token);

            var response = await _client.GetAsync($"GetGlobalHistoricalQuotesRange?{queryString}").ConfigureAwait(false);

            response.EnsureSuccessStatusCode();
        
            var result = await response.Content.ReadAsAsync<XigniteGlobalHistoricalQuotes>().ConfigureAwait(false);
            _logger.LogDebug("GetGlobalHistoricalQuotesRange({Identifier}) returned {QuoteCount} quotes", tickerSymbol, result.HistoricalQuotes.Length);
        
            return result;
        }
    }
}