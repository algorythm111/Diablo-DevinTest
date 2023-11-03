using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Services.Models;
using EM.Services.Providers.CurrencyRates;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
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
        private readonly ICompanyRepository _companyRepo;

        /// <summary>
        /// Currency FX Rates API
        /// </summary>
        /// <param name="currencyRatesProvider"></param>
        public CurrencyController(ICurrencyRatesProvider currencyRatesProvider, ICompanyRepository companyRepo)
        {
            _currencyRatesProvider = currencyRatesProvider;
            _companyRepo = companyRepo;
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
        [Route("{companyId:decimal}/getExchangeRate")]
        [ResponseType(typeof(CurrencyRate))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetCurrencyRateByDateRange(decimal companyId, DateTime dateFrom, DateTime dateTo)
        {
            var companyData = await _companyRepo.GetCompanyCurrencyData(companyId);
            if (companyData is null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid company.");

            var currencySettings = companyData.CurrencySettings;
            if (currencySettings is null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Currency setting is not configured for this company.");

            if (!currencySettings.AllowMultiCurrency)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Multi currency is not allowed for this company.");

            var availableCurrencies = currencySettings.Currencies.Select(s => s.IsoSymbol);

            var exchangeRates = await _companyRepo.GetExchangeRates(availableCurrencies, dateFrom, dateTo);
            
            return Request.CreateResponse(new { exchangeRates });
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
        [Route("{companyId:decimal}/deleteExchangeRate")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteExchangeRate(decimal companyId, [FromUri] int[] rateIds)
        {
            var deleteOperations = new Task[rateIds.Length];

            foreach (var exchangeId in rateIds)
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
        [Transaction(Web = true)]
        public HttpResponseMessage CreateExchangeRate(decimal companyId, NewCurrencyRate newCurrencyRate)
        {
            return Request.CreateResponse(HttpStatusCode.OK);
        }

        [HttpPost]
        [Route("{companyId:decimal}/updateExchangeRate")]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateExchangeRate(decimal companyId, NewCurrencyRate newCurrencyRate)
        {
            return Request.CreateResponse(HttpStatusCode.OK);
        }

    }
}