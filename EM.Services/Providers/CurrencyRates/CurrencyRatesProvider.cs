using EM.Services.Enums.CurrencyRates;
using EM.Services.Models;
using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using NewRelic.Api.Agent;

namespace EM.Services.Providers.CurrencyRates
{
    /// <summary>
    /// Class that uses for getting currency Foreign Exchange Rates
    /// </summary>
    public class CurrencyRatesProvider : ICurrencyRatesProvider
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public string BaseCurrencyCode { get; protected set; } = "USD";

        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private string CurrencyProvider = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("CurrencyRateServiceProvider"))
                ? ProviderType.XIgnite.ToString()
                : ConfigurationManager.AppSettings.Get("CurrencyRateServiceProvider");
        private string CurrencyRateServiceUrl = ConfigurationManager.AppSettings.Get("CurrencyRateServiceUrl");

        public CurrencyRatesProvider(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private IEnumerable<Currency> AvailableCurrencies { get; set; }

        /// <summary>
        /// Available currencies fro FX Rates
        /// </summary>
        /// <returns>An Array of Currency</returns>
        [Transaction]
        public IEnumerable<Currency> GetAvailableCurrencies()
        {
            return AvailableCurrencies == null
                ? RetrieveAvailableCurrencies()
                : AvailableCurrencies;
        }

        /// <summary>
        /// Get Currency FX Rates for particular Date
        /// </summary>
        /// <param name="currency"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns>CurrencyRateResponse</returns>
        [Transaction]
        public async Task<CurrencyRateResponse> GetCurrencyRateByDateRange(Currency currency, DateTime startDate, DateTime endDate)
        {
            var response = new CurrencyRateResponse();
            string baseUrl = CurrencyRateServiceUrl;
            if (currency.Symbol == BaseCurrencyCode)
            {
                response.Error = new Exception($"Currency cannot be equal to {BaseCurrencyCode}");
                return response;
            }
            if (string.IsNullOrEmpty(baseUrl))
            {
                return null;
            }

            log.Debug($"Start request currency rate for {currency} to USD by {CurrencyProvider}");

            try
            {

                var url = $"{baseUrl}/bydaterange";

                var request = GetCurrencyRateByDateRangeRequest(currency, startDate, endDate);

                var apiResponse = _httpClientFactory
                    .CreateClient("WithConnectionPerServer")
                    .PostAsJsonAsync(url, request).GetAwaiter().GetResult();

                var contractResolver = new CamelCasePropertyNamesContractResolver();
                var apiResponseBodyString = await apiResponse.Content.ReadAsStringAsync();
                log.Debug($"Request currency rate response body {apiResponseBodyString}");

                if (apiResponse.IsSuccessStatusCode)
                {

                    var apiResponseBody = JsonConvert.DeserializeObject<CurrencyRateByDateRangeResponse>(apiResponseBodyString, new JsonSerializerSettings()
                    {
                        ContractResolver = contractResolver,
                        Formatting = Formatting.Indented
                    });
                    var rates = ConvertCurrencyRateResponseData(apiResponseBody.Data, currency);
                    response.Rates = rates;
                }
                else
                {
                    var currencyRateErrrorResponse = JsonConvert.DeserializeObject<CurrencyRatesResponseError>(apiResponseBodyString, new JsonSerializerSettings()
                    {
                        ContractResolver = contractResolver,
                        Formatting = Formatting.Indented
                    });
                    var sb = new StringBuilder();
                    foreach (var error in currencyRateErrrorResponse.Errors)
                    {
                        sb.Append($"{error}\n");
                        var ex = new Exception(error);
                        log.Error("Error while fetching currency rates. Response error: " + error, ex);
                    }
                    var errorMessage = sb.ToString();
                    throw new Exception(errorMessage);
                }
                return response;
            }
            catch (Exception ex)
            {
                response.Error = ex;
                log.Error("Error while fetching currency rates: " + ex.Message, ex);
            }
            return response;
        }

        [Trace]
        private IEnumerable<CurrencyRate> ConvertCurrencyRateResponseData(
            CurrencyRateResponseData[] data, Currency currency)
        {
            var rates = data.Select(x => new CurrencyRate()
            {
                AsOfDate = x.AsOfDate,
                AverageRate = x.AverageRate,
                CloseRate = x.CloseRate,
                CreateDate = x.CreateDate,
                CurrencySymbol = currency.Symbol,
                CurrencyName = currency.Name,
                HighRate = x.HighRate,
                LowRate = x.LowRate,
                OpenRate = x.OpenRate
            });
            return rates;
        }

        [Trace]
        private CurrencyRateByDateRangeRequest GetCurrencyRateByDateRangeRequest(
            Currency currency, DateTime startDate, DateTime endDate)
        {
            if (endDate == null || startDate == null)
            {
                throw new ArgumentNullException("DateRange", "Date Range Cannot be empty");
            }
            var request = new CurrencyRateByDateRangeRequest()
            {
                Currency = BaseCurrencyCode,
                StartDate = startDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                EndDate = endDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                TargetCurrency = currency.Symbol,
                Provider = CurrencyProvider
            };
            return request;
        }

        [Trace]
        private IEnumerable<Currency> RetrieveAvailableCurrencies()
        {
            string baseUrl = CurrencyRateServiceUrl;

            if (string.IsNullOrEmpty(baseUrl))
            {
                return null;
            }

            try
            {
                var url = $"{baseUrl}/supportedTargetCurrencies";
                var apiResponseBodyString = _httpClientFactory
                    .CreateClient("WithConnectionPerServer")
                    .GetStringAsync(url)
                    .GetAwaiter()
                    .GetResult();

                var contractResolver = new CamelCasePropertyNamesContractResolver();
                var currencies = JsonConvert.DeserializeObject<IEnumerable<Currency>>(apiResponseBodyString, new JsonSerializerSettings()
                {
                    ContractResolver = contractResolver,
                    Formatting = Formatting.Indented
                });
                return currencies;
            }
            catch (Exception ex)
            {
                log.Error("Error while fetching currency rates: " + ex.Message, ex);
                throw ex;
            }
        }
    }
}
