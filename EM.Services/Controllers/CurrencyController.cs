using EM.BusinessLogic.Interfaces.Results;
using EM.Services.Models;
using EM.Services.Providers.CurrencyRates;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using Task = System.Threading.Tasks.Task;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Currency Exchange Rates.
    /// </summary>
    [RoutePrefix("currency")]
    public class CurrencyController : BaseController
    {
        private readonly ICurrencyRatesProvider _currencyRatesProvider;

        /// <summary>
        /// Currency FX Rates API
        /// </summary>
        /// <param name="currencyRatesProvider"></param>
        public CurrencyController(ICurrencyRatesProvider currencyRatesProvider)
        {
            _currencyRatesProvider = currencyRatesProvider;
        }

        /// <summary>
        /// Get Currency Rate By Date Range
        /// </summary>
        /// <param name="dateFrom"></param>
        /// <param name="dateTo"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("getCurrencyRateByDateRange")]
        [ResponseType(typeof(CurrencyRatesDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCurrencyRateByDateRange(DateTime dateFrom, DateTime dateTo)
        {
            //var baseCurrencyCode = _currencyRatesProvider.BaseCurrencyCode;
            var response = new List<CurrencyRate>()
            {
                new CurrencyRate
                {
                    CreateDate =DateTime.UtcNow,
                    AsOfDate = DateTime.UtcNow,
                    OpenRate = 7.2M,
                    HighRate = 7.9M,
                    LowRate = 6.9M,
                    CloseRate = 7.7M,
                    AverageRate = 7.3M,
                    CurrencySymbol = "USD",
                    CurrencyName = "United State Dollar"
                 },
                new CurrencyRate
                {
                    CreateDate =DateTime.UtcNow,
                    AsOfDate = DateTime.UtcNow,
                    OpenRate = 8.2M,
                    HighRate = 8.9M,
                    LowRate = 7.9M,
                    CloseRate = 8.7M,
                    AverageRate = 8.3M,
                    CurrencySymbol = "USD",
                    CurrencyName = "United State Dollar"
                }
            };
            //var availableCurrencies = _currencyRatesProvider.GetAvailableCurrencies().Where(x => x.Symbol != baseCurrencyCode);
            //foreach (var availableCurrency in availableCurrencies)
            //{
            //    var res = await _currencyRatesProvider.GetCurrencyRateByDateRange(availableCurrency, dateFrom, dateTo);
            //    if (res != null)
            //    {
            //        if (res.Error != null)
            //        {
            //            throw res.Error;
            //        }
            //        response.AddRange(res.Rates);
            //    }
            //}
            return Request.CreateResponse(new { response });
        }

        /// <summary>
        /// Get Currency Rate By Date Range
        /// </summary>
        /// <param name="dateFrom"></param>
        /// <param name="dateTo"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpDelete]
        [Route("deleteExchangeRate")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteExchangeRate(int[] exchageIds)
        {
            var deleteOperations = new Task[exchageIds.Length];

            foreach (var exchangeId in exchageIds)
            {
            }

            await Task.WhenAll(deleteOperations);
            return Request.CreateResponse(HttpStatusCode.OK);
        }

        /// <summary>
        /// Get Currency Rate By Date Range
        /// </summary>
        /// <param name="dateFrom"></param>
        /// <param name="dateTo"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPost]
        [Route("{companyId:decimal}/createExchangeRate")]
        [ResponseType(typeof(CurrencyRatesDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateExchangeRate(decimal companyId, CurrencyRatesDTO fsd)
        {
            return Request.CreateResponse(HttpStatusCode.OK);
        }
    }

    public class CurrencyRateRequestDTO
    {
        public int CompanyId { get; set; }
        public IEnumerable<string> CurrencySymbols { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
    }
}