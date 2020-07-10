using EM.Services.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Net.Http;
using System.Web.Http.Description;
using EM.Services.Attributes;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Currency Exchange Rates.
    /// </summary>
    [RoutePrefix("currency")]
    public class CurrencyController : BaseController
    {
        private readonly CurrencyRatesProvider _currencyRatesProvider;

        public CurrencyController(CurrencyRatesProvider currencyRatesProvider)
        {
            if (currencyRatesProvider == null)
                throw new ArgumentNullException(nameof(currencyRatesProvider));
            _currencyRatesProvider = currencyRatesProvider;
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="dateFrom"></param>
        /// <param name="dateTo"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("getCurrencyRateByDateRange")]
        [ResponseType(typeof(IEnumerable<CurrencyRatesProvider.CurrencyRateByDatesResponse>))]
        public async Task<HttpResponseMessage> GetCurrencyRateByDateRange(DateTime dateFrom, DateTime dateTo)
        {
            var response = new List<CurrencyRatesProvider.CurrencyRateByDatesResponse>();
            var curencies = new[] { "EUR", "CNY" };
            foreach(var curency in curencies)
            {
                var rates = await _currencyRatesProvider.GetCurrencyRateByDateRange(curency, dateFrom, dateTo);
                response.Add(rates);
            }
            return Request.CreateResponse(new { response });
        }
    }
}