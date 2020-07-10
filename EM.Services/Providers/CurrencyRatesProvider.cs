using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using EM.BusinessLogic.Logging;
using EM.Services.Enums.CurrencyRates;
using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace EM.Services.Providers
{
    public class CurrencyRatesProvider
    {
        public class CurrencyRateByDatesResponse
        {
            public class CurrencyRateResponseData
            {
                public DateTime CreateDate { get; set; }
                public DateTime AsOfDate { get; set; }
                public decimal OpenRate { get; set; }
                public decimal HighRate { get; set; }
                public decimal LowRate { get; set; }
                public decimal CloseRate { get; set; }
                public decimal AverageRate { get; set; }
                public DateTime StartDate { get; set; }
                public DateTime EndDate { get; set; }
            }
            public CurrencyRateResponseData[] Data { get; set; }  
            public string Currency { get; set; }
            public string TargetCurrency { get; set; }
            public string Provider { get; set; }
        }
        private class CurrencyRateByDatesRequest
        {
            public string[] dates;
            public string currency;
            public string targetCurrency;
            public string provider;
        }
        private class CurrencyRateByDateRangeRequest
        {
            public string startDate;
            public string endDate;
            public string currency;
            public string targetCurrency;
            public string provider;
        }

        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static CurrencyRatesProvider _instance;
        private static HttpClient httpClient = new HttpClient(new HttpClientHandler() { MaxConnectionsPerServer = 5 });
        private static object locker = new object();

        private string CurrencyProvider = ProviderType.XIgnite.ToString();
        private string BaseCurrency = "USD";
        private string CurrencyRateServiceUrl = ConfigurationManager.AppSettings.Get("CurrencyRateServiceUrl");

        public async Task<CurrencyRateByDatesResponse> GetCurrencyRateByDates(string currency, IEnumerable<DateTime> dates)
        {
            if (currency == BaseCurrency)
            {
                return null;
            }
            log.Debug($"Start request currency rate for {currency} to USD by {CurrencyProvider}");
            try
            {
                string baseUrl = CurrencyRateServiceUrl;
                if (string.IsNullOrEmpty(baseUrl))
                {
                    return null;
                }
                var url = $"{baseUrl}/bydates";

                var request = new CurrencyRateByDatesRequest()
                {
                    currency = BaseCurrency,
                    dates = dates.Select(x => x.ToString("yyyy-MM-ddTHH:mm:ssZ")).ToArray(),
                    targetCurrency = currency,
                    provider = CurrencyProvider
                };

                var response = httpClient.PostAsJsonAsync(url, request).GetAwaiter().GetResult();

                log.Debug($"Request currency rate response {response}");
                var contractResolver = new CamelCasePropertyNamesContractResolver();
                var body = await response.Content.ReadAsStringAsync();

                var CurrencyRateResponse = JsonConvert.DeserializeObject<CurrencyRateByDatesResponse>(body, new JsonSerializerSettings()
                {
                    ContractResolver = contractResolver,
                    Formatting = Formatting.Indented
                });
                return CurrencyRateResponse;
            }
            catch (Exception ex)
            {
                log.Error("Error while fetching currency rates: " + ex.Message, ex);
            }
            return null;
        }

        public async Task<CurrencyRateByDatesResponse> GetCurrencyRateByDateRange(string currency, DateTime startDate, DateTime endDate)
        {
            if (currency == BaseCurrency)
            {
                return null;
            }
            log.Debug($"Start request currency rate for {currency} to USD by {CurrencyProvider}");
            try
            {
                string baseUrl = CurrencyRateServiceUrl;
                if (string.IsNullOrEmpty(baseUrl))
                {
                    return null;
                }
                var url = $"{baseUrl}/bydaterange";

                var request = new CurrencyRateByDateRangeRequest()
                {
                    currency = BaseCurrency,
                    startDate = startDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    endDate = endDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    targetCurrency = currency,
                    provider = CurrencyProvider
                };

                var response = httpClient.PostAsJsonAsync(url, request).GetAwaiter().GetResult();

                log.Debug($"Request currency rate response {response}");
                var contractResolver = new CamelCasePropertyNamesContractResolver();
                var bodyResponse = await response.Content.ReadAsStringAsync();

                var CurrencyRateResponse = JsonConvert.DeserializeObject<CurrencyRateByDatesResponse>(bodyResponse, new JsonSerializerSettings()
                {
                    ContractResolver = contractResolver,
                    Formatting = Formatting.Indented
                });
                return CurrencyRateResponse;
            }
            catch (Exception ex)
            {
                log.Error("Error while fetching currency rates: " + ex.Message, ex);
            }
            return null;
        }

    }
}