using AutoMapper;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.FxRates;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.FxRates;
using EM.Entities.Results;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Foreign exchange currency rate APIs.
    /// </summary>
    [RoutePrefix("FxRate")]
    public class FxRateController : BaseController
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<FxRateController>();
        private readonly ICompanyRepository _companyRepo;
        private readonly IFxRateRepository _fxRateRepo;

        /// <summary>
        /// Foreign exchange currency rate APIs.
        /// </summary>
        /// <param name="companyRepo"></param>
        /// <param name="fxRateRepo"></param>
        public FxRateController(ICompanyRepository companyRepo, IFxRateRepository fxRateRepo)
        {
            _companyRepo = companyRepo;
            _fxRateRepo = fxRateRepo;
        }

        /// <summary>
        /// Get Fx rate(s) along with override rate(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="dateFrom"></param>
        /// <param name="dateTo"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(FxRateViewResultDTO))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetCurrencyRateByDateRange(DateTime dateFrom, DateTime dateTo)
        {
            if (!CanRead())
                return Request.CreateResponse(HttpStatusCode.Forbidden, "Not authorized");

            var companyId = SessionVars.CompanyID;
            var companyData = _companyRepo.GetBasicCompanyById(companyId);
            if (companyData is null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid company.");

            var currencySettings = companyData.CurrencySettings;
            if (currencySettings is null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Currency setting is not configured for this company.");

            if (!currencySettings.AllowMultiCurrency)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Multi currency is not allowed for this company.");

            var availableCurrencies = currencySettings.Currencies.Select(s => s.IsoSymbol);

            var rates = await _fxRateRepo.GetExchangeRates(companyId, availableCurrencies, dateFrom, dateTo);
            var exchangeRates = Mapper.Map<IList<FxRateViewResultDTO>>(rates);

            return Request.CreateResponse(new { exchangeRates });
        }

        /// <summary>
        /// Delete Fx override rate(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="rateIds"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpDelete]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DeleteExchangeRate([FromUri] decimal[] rateIds)
        {

            ISaveResult result;
            try
            {
                if (!CanWrite())
                    return Request.CreateResponse(HttpStatusCode.Forbidden, "Not authorized");

                result = await _fxRateRepo.DeleteOverrideRatesAsync(SessionVars.CompanyID, rateIds);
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
        /// <param name="companyId"></param>
        /// <param name="fxRateToCreateDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> CreateExchangeRate(FxRateToCreateDTO fxRateToCreateDto)
        {
            ISaveResult result;
            try
            {
                if (!CanWrite())
                    return Request.CreateResponse(HttpStatusCode.Forbidden, "Not authorized");

                var fxRateToCreate = Mapper.Map<FxRateToCreate>(fxRateToCreateDto);
                result = await fxRateToCreate.SaveAsync(_fxRateRepo, SessionVars.CompanyID,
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
        /// <param name="companyId"></param>
        /// <param name="fxRateToUpdateDto"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the currency exchange rates. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpPut]
        [Route("")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> UpdateExchangeRate(FxRateToUpdateDTO fxRateToUpdateDto)
        {
            ISaveResult result;
            try
            {
                if (!CanWrite())
                    return Request.CreateResponse(HttpStatusCode.Forbidden, "Not authorized");

                var fxRateToUpdate = Mapper.Map<FxRateToUpdate>(fxRateToUpdateDto);
                result = await fxRateToUpdate.UpdateAsync(_fxRateRepo, SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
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

        #region Private Method

        private bool CanWrite()
        {
            return SessionVars.RoleID == (int)RoleEnum.Stock_Option_Admin ||
                 SessionVars.RoleID == (int)RoleEnum.ESPP_Plan_Admin;
        }

        private bool CanRead()
        {
            return SessionVars.RoleID == (int)RoleEnum.Stock_Option_Admin ||
                   SessionVars.RoleID == (int)RoleEnum.ESPP_Plan_Admin ||
                   SessionVars.RoleID == (int)RoleEnum.EM_TEST_DRIVE ||
                   //SessionVars.RoleID == (int)RoleEnum.acc //Accouting set-up role.

                   //SessionVars.RoleID == (int)RoleEnum.u|| -- Data uploader role.
                   SessionVars.RoleID == (int)RoleEnum.Broker ||
                   SessionVars.RoleID == (int)RoleEnum.Brokerage_Operations ||
                   SessionVars.RoleID == (int)RoleEnum.Broker_CSR ||
                   //SessionVars.RoleID == (int)RoleEnum.br||//Broker integrator.
                   SessionVars.RoleID == (int)RoleEnum.Accounting_Anonymous ||
                   SessionVars.RoleID == (int)RoleEnum.Accounting_C ||
                   //SessionVars.RoleID == (int)RoleEnum.Demo_Account_Setup ||//Accounting set-up
                   SessionVars.RoleID == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN ||
                   SessionVars.RoleID == (int)RoleEnum.ESPP_ACCOUNTING_ANONYMOUS ||
                    SessionVars.RoleID == (int)RoleEnum.Demo_Account_Setup;

        }
        #endregion
    }
}