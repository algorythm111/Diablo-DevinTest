using AutoMapper;
using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.DTO.FxRates;
using EM.Entities.Results;
using EM.Services.Helpers;
using EM.Services.Models;
using EM.Services.Providers.CurrencyRates;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Handles Currency Exchange Rates.
    /// </summary>
    [RoutePrefix("currency")]
    public class CurrencyController : BaseController
    {
        #region Const Variables

        /// <summary>
        /// Error Message: InvalidCompany
        /// </summary>
        public const string InvalidCompany = "Invalid company.";

        /// <summary>
        /// Error Message: InvalidCurrencySettings
        /// </summary>
        public const string InvalidCurrencySettings = "Currency setting is not configured for this company.";

        /// <summary>
        /// Error Message: MultiCurrencyNotAllowed
        /// </summary>
        public const string MultiCurrencyNotAllowed = "Multi currency is not allowed for this company.";

        #endregion

        private readonly ICompanyRepository _companyRepo;
        private readonly ICurrencyRatesProvider _currencyRatesProvider;
        private readonly IFxRateRepository _fxRateRepository;

        /// <summary>
        /// Currency FX Rates API
        /// </summary>
        /// <param name="companyRepo"></param>
        /// <param name="currencyRatesProvider"></param>
        /// <param name="fxRateRepository"></param>
        public CurrencyController(ICompanyRepository companyRepo, ICurrencyRatesProvider currencyRatesProvider, IFxRateRepository fxRateRepository)
        {
            _companyRepo = companyRepo;
            _currencyRatesProvider = currencyRatesProvider;
            _fxRateRepository = fxRateRepository;
        }

        /// <summary>
        /// Get Fx rate(s) along with override rate(s).
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("FxRate")]
        [ResponseType(typeof(FxRateViewResultDTO))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetExchangeRateAsync(int pageSize, int page, string filters, string sort)
        {
            var deserializedFilters = !string.IsNullOrWhiteSpace(filters) ?
                        JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) :
                        new Dictionary<string, List<string>>();

            var sortDto = !string.IsNullOrWhiteSpace(sort) ?
                JsonConvert.DeserializeObject<SortDTO>(sort) :
                new SortDTO();

            var companyId = SessionVars.CompanyID;
            var companyData = _companyRepo.GetBasicCompanyById(companyId);
            if (companyData is null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, InvalidCompany);

            var currencySettings = companyData.CurrencySettings;
            if (currencySettings is null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, InvalidCurrencySettings);

            if (!currencySettings.AllowMultiCurrency)
                return Request.CreateResponse(HttpStatusCode.BadRequest, MultiCurrencyNotAllowed);

            var availableCurrencies = currencySettings.Currencies.Select(s => s.IsoSymbol);

            var (rates, totalResults) = await _fxRateRepository.GetExchangeRates(companyId, availableCurrencies, pageSize, page, deserializedFilters, sortDto);
            var exchangeRates = Mapper.Map<IList<FxRateViewResultDTO>>(rates);

            return Request.CreateResponseMessage(exchangeRates, totalResults);
        }

        /// <summary>
        /// Delete Fx override rate(s).
        /// </summary>
        /// <param name="rateIds"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpDelete]
        [Route("FxRate")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteExchangeRateAsync([FromUri] decimal[] rateIds)
        {

            ISaveResult result;
            try
            {
                result = await _fxRateRepository.DeleteOverrideRatesAsync(SessionVars.CompanyID, rateIds);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unexpected error while deleting Fx override rate(s).");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while deleting Fx override rate(s).");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
        }


        /// <summary>
        /// Create a new Fx override rate
        /// </summary>
        /// <param name="fxRateToCreateDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("FxRate")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> CreateExchangeRateAsync(FxRateToCreateDTO fxRateToCreateDto)
        {
            ISaveResult result;
            try
            {
                var fxRateToCreate = Mapper.Map<FxRateToCreate>(fxRateToCreateDto);
                result = await fxRateToCreate.SaveAsync(_fxRateRepository, SessionVars.CompanyID,
                   SessionVars.UserID, SessionVars.RoleID);

                return Request.CreateResponse(result.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest, result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error saving the Fx override rate(s).");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an issue saving the Fx override rate(s).");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Update Fx override rate.
        /// </summary>
        /// <param name="fxRateToUpdateDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("FxRate")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdateExchangeRateAsync(FxRateToUpdateDTO fxRateToUpdateDto)
        {
            ISaveResult result;
            try
            {
                var fxRateToUpdate = Mapper.Map<FxRateToUpdate>(fxRateToUpdateDto);
                result = await fxRateToUpdate.UpdateAsync(_fxRateRepository, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
                return Request.CreateResponse(result.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest, result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error updating the Fx override rate(s).");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an issue updating the Fx override rate(s).");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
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