using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using EM.BusinessLogic.Logging;
using EM.Services.Enums.CurrencyRates;
using EM.Services.Models;
using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace EM.Services.Providers
{
    /// <summary>
    /// Class that uses for getting currency Foreign Exchange Rates
    /// </summary>
    public class CurrencyRatesProvider : ICurrencyRatesProvider
    {
        private class CurrencyRateResponseData
        {
            public DateTime CreateDate { get; set; }
            public DateTime AsOfDate { get; set; }
            public decimal OpenRate { get; set; }
            public decimal HighRate { get; set; }
            public decimal LowRate { get; set; }
            public decimal CloseRate { get; set; }
            public decimal AverageRate { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }
        private class CurrencyRateByDateRangeResponse
        {

            public CurrencyRateResponseData[] Data { get; set; }
            public string Currency { get; set; }
            public string TargetCurrency { get; set; }
            public string Provider { get; set; }
        }
        private class CurrencyRateByDateRangeRequest
        {
            public string startDate;
            public string endDate;
            public string currency;
            public string targetCurrency;
            public string provider;
        }
        private class CurrencyRatesResponseError
        {
            public IEnumerable<string> Errors { get; set; }
        }

        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static HttpClient httpClient = new HttpClient(new HttpClientHandler() { MaxConnectionsPerServer = 5 });

        private string CurrencyProvider = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("CurrencyRateServiceProvider"))
                ? ProviderType.XIgnite.ToString()
                : ConfigurationManager.AppSettings.Get("CurrencyRateServiceProvider");
        private string BaseCurrencyCode = "USD";
        private string CurrencyRateServiceUrl = ConfigurationManager.AppSettings.Get("CurrencyRateServiceUrl");
        private IEnumerable<Currency> AvailableCurrencies { get; set; }

        /// <summary>
        /// Available currencies fro FX Rates
        /// </summary>
        /// <returns>An Array of Currency</returns>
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

                var apiResponse = httpClient.PostAsJsonAsync(url, request).GetAwaiter().GetResult();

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

        private CurrencyRateByDateRangeRequest GetCurrencyRateByDateRangeRequest(
            Currency currency, DateTime startDate, DateTime endDate)
        {
            if (endDate == null || startDate == null)
            {
                throw new ArgumentNullException("DateRange", "Date Range Cannot be empty");
            }
            var request = new CurrencyRateByDateRangeRequest()
            {
                currency = BaseCurrencyCode,
                startDate = startDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                endDate = endDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                targetCurrency = currency.Symbol,
                provider = CurrencyProvider
            };
            return request;
        }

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
                var apiResponseBodyString = httpClient.GetStringAsync(url).GetAwaiter().GetResult();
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
