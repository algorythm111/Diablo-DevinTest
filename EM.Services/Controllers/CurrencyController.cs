using EM.Services.Models;
using EM.Services.Providers.CurrencyRates;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Common;
using EM.Services.Models;
using EM.Services.Providers.CurrencyRates;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Currency Exchange Rates.
    /// </summary>
    [RoutePrefix("currency")]
    public class CurrencyController : BaseController
    {
        private readonly ICurrencyRatesProvider _currencyRatesProvider;
        private readonly IFxRateRepository _fxRateRepository;

        /// <summary>
        /// Currency FX Rates API
        /// </summary>
        /// <param name="currencyRatesProvider"></param>
        /// <param name="fxRateRepository"></param>
        public CurrencyController(ICurrencyRatesProvider currencyRatesProvider, IFxRateRepository fxRateRepository)
        {
            _currencyRatesProvider = currencyRatesProvider;
            _fxRateRepository = fxRateRepository;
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
        public async Task<HttpResponseMessage> GetCurrencyRateByDateRange(DateTime dateFrom, DateTime dateTo)
        {
            var baseCurrencyCode = _currencyRatesProvider.BaseCurrencyCode;
            var response = new List<CurrencyRate>();
            var availableCurrencies = _currencyRatesProvider.GetAvailableCurrencies().Where(x => x.Symbol != baseCurrencyCode);
            foreach (var availableCurrency in availableCurrencies)
            {
                var res = await _currencyRatesProvider.GetCurrencyRateByDateRange(availableCurrency, dateFrom, dateTo);
                if (res != null)
                {
                    if (res.Error != null)
                    {
                        throw res.Error;
                    }
                    response.AddRange(res.Rates);
                }
            }
            return Request.CreateResponse(new { response });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="date"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("rate")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetRate(string from, string to, DateTime date, CancellationToken cancellationToken)
        {
            var result = await _fxRateRepository.GetLastKnownRate(from, to, date, SessionVars.CompanyID, cancellationToken);
            if (result.HasValue) return Request.CreateResponse(new PrimitiveDTO() { Value = result.Value });
            return Request.CreateResponse(HttpStatusCode.BadRequest);
        }
    }
}