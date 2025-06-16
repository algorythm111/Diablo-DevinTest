using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Accounting.PeriodsEndClose;
using EM.BusinessLogic.Accounting.RechargeDetails;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes;
using EM.DTO;
using EM.DTO.Accounting;
using EM.DTO.Accounting.PerformanceFactors;
using EM.DTO.Accounting.PeriodsEndClose;
using EM.DTO.Accounting.RechargeDetails;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.DTO.Common;
using EM.DTO.Taxes;
using EM.Entities.Results;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.Accounting.LockDowns;
using EM.DTO.Accounting.LockDowns;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Operates on objects/setting under accounting.
    /// </summary>

    [RoutePrefix("accounting")]
    public class AccountingController : BaseController
    {
        private readonly IAccountingRepository _accountingRepository;
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<AccountingController>();
        private readonly IAccountingValidationRepository _accValidationRepository;

        /// <summary>
        /// Default controller with dependency injection
        /// </summary>
        /// <param name="accountingRepository"></param>
        /// <param name="accountValidationRepository"></param>
        public AccountingController(IAccountingRepository accountingRepository, IAccountingValidationRepository accountValidationRepository)
        {
            _accountingRepository = accountingRepository;
            _accValidationRepository = accountValidationRepository;
        }

        /// <summary>
        /// Get dropdown options for accounting pages
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("accountingOptions")]
        [ResponseType(typeof(AccountingOptionsDTO))]
        [Trace]
        public HttpResponseMessage GetAccountingOptions()
        {
            var accountingOptions = _accountingRepository.GetAccountingOptions(SessionVars.CompanyID);
            var dtos = Mapper.Map<AccountingOptionsDTO>(accountingOptions);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

#region Forfeiture Percentages
        /// <summary>
        /// Gets list of Forfeiture Percentages for a company.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("forfeiturepercentages")]
        [ResponseType(typeof(MetaData<List<ForfeiturePercentageDTO>>))]
        [Trace]
        public HttpResponseMessage GetForfeiturePercentages()
        {
            var percentages = _accountingRepository.GetForfeiturePercetagesList(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ForfeiturePercentageDTO>>(percentages);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets details of a single forfeiture percentage
        /// </summary>
        /// <param name="id">PK</param>
        /// <returns></returns>
        [HttpGet]
        [Route("forfeiturepercentages/{id}")]
        [ResponseType(typeof(MetaData<ForfeiturePercentageDTO>))]
        [Trace]
        public HttpResponseMessage GetForfeiturePercentage(int id)
        {
            var percentage = _accountingRepository.GetForfeiturePercentage(SessionVars.CompanyID, id);
            var dto = Mapper.Map<ForfeiturePercentageDTO>(percentage);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Create Forfeiture Percentage
        /// </summary>
        /// <param name="model">Forfeiture percentage object</param>
        /// <returns></returns>
        [HttpPost]
        [Route("forfeiturepercentages")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateForfeiturePercentage(ForfeiturePercentageDTO model)
        {
            ForfeiturePercentage percent;
            try
            {
                percent = Mapper.Map<ForfeiturePercentage>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map the forfeiture percentage");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to save forfeiture percentage.");
                var errResponse = Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
                return errResponse;
            }

            percent.CompanyId = SessionVars.CompanyID;
            var result = percent.Save(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(HttpStatusCode.OK, result);
            return response;
        }

        /// <summary>
        /// Update Forfeiture Percentage
        /// </summary>
        /// <param name="model">Forfeiture percentage object</param>
        /// <param name="id">Primary key</param>
        /// <returns></returns>
        [HttpPut]
        [Route("forfeiturepercentages/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateForfeiturePercentage(ForfeiturePercentageDTO model, int id)
        {
            ForfeiturePercentage percent;
            try
            {
                percent = Mapper.Map<ForfeiturePercentage>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map the forfeiture percentage");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to save forfeiture percentage.");
                var errResponse = Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
                return errResponse;
            }

            percent.CompanyId = SessionVars.CompanyID;
            var result = percent.Save(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            var response = Request.CreateResponse(HttpStatusCode.OK, result);
            return response;
        }


        /// <summary>
        /// Delete a forfeiture percentage
        /// </summary>
        /// <param name="id">PK of forfeiture percentage to delete</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("forfeiturepercentages/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteForfeiturePercentage(int id)
        {
            ISaveResult result = new SaveResult();
            try
            {
                result = _accountingRepository.DeleteForfeiturePercentage(id, SessionVars.CompanyID);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to delete forfeiture percentage");
                result.Errors.Add("Unable to delete forfeiture percentage");
            }

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);

        }
        #endregion

#region Pricing Term Expected Life
        /// <summary>
        /// Get a list of pricing term option expected lives
        /// </summary>
        /// <returns>a list of expected lives</returns>
        [HttpGet]
        [Route("expectedlives")]
        [ResponseType(typeof(MetaData<List<PricingTermExpectedLifeDTO>>))]
        [Trace]
        public HttpResponseMessage GetExpectedLives()
        {
            var lives = _accountingRepository.GetExpectedLivesList(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<PricingTermExpectedLifeDTO>>(lives);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get details of a single pricing term option expected life.
        /// </summary>
        /// <param name="id">PK</param>
        /// <returns>Expected life details</returns>
        [HttpGet]
        [Route("expectedlives/{id}")]
        [ResponseType(typeof(MetaData<PricingTermExpectedLifeDTO>))]
        [Trace]
        public HttpResponseMessage GetExpectedLife(int id)
        {
            var life = _accountingRepository.GetExpectedLife(SessionVars.CompanyID, id);
            var dto = Mapper.Map<PricingTermExpectedLifeDTO>(life);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Save a pricing term expected life.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("expectedlives")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateExpectedLife(PricingTermExpectedLifeDTO model)
        {
            PricingTermExpectedLife expectedLife;
            try
            {
                expectedLife = Mapper.Map<PricingTermExpectedLife>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map the expected life");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to save expected life.");
                var errResponse = Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
                return errResponse;
            }
            expectedLife.CompanyId = SessionVars.CompanyID;
     
            var result = expectedLife.Save(_accountingRepository, SessionVars.UserID);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Save a pricing term expected life.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="id">PK</param>
        /// <returns></returns>
        [HttpPut]
        [Route("expectedlives/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateExpectedLife(PricingTermExpectedLifeDTO model, int id)
        {
            PricingTermExpectedLife expectedLife;
            try
            {
                expectedLife = Mapper.Map<PricingTermExpectedLife>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map the expected life");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to save expected life.");
                var errResponse = Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
                return errResponse;
            }
            expectedLife.CompanyId = SessionVars.CompanyID;
            
            var result = expectedLife.Save(_accountingRepository,SessionVars.UserID);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }


        /// <summary>
        /// Delete a pricing term expected life
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("expectedlives/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteExpectedLife(int id)
        {
            ISaveResult result = new SaveResult();
            try
            {
                result = _accountingRepository.DeletePricingTermExpectedLife(id);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to delete expected life");
                result.Errors.Add("Unable to delete expected life");
            }

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        #endregion

#region Dividend Rates
        /// <summary>
        /// returns a list of dividend rates under a security.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("dividendrates")]
        [ResponseType(typeof(MetaData<List<DividendRateDTO>>))]
        [Trace]
        public HttpResponseMessage GetDividendRates()
        {
            var rates = _accountingRepository.GetDividendRates(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DividendRateDTO>>(rates);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Create dividend rate
        /// </summary>
        /// <param name="model">Infomation about Dividend rate to save</param>
        [HttpPost]
        [Route("dividendrates")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateDividendRate(DividendRateDTO model)
        {
            DividendRate rate = new DividendRate();
            try
            {
                rate = Mapper.Map<DividendRate>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map the dividend rate");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to save dividend rate.");
                var errResponse = Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
                return errResponse;
            }

            var result = rate.Save(_accountingRepository, true);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update dividend rate
        /// </summary>
        /// <param name="model">Infomation about Dividend rate to save</param>
        [HttpPut]
        [Route("dividendrates")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateDividendRate(DividendRateDTO model)
        {
            DividendRate rate = new DividendRate();
            try
            {
                rate = Mapper.Map<DividendRate>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map the dividend rate");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to save dividend rate.");
                var errResponse = Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
                return errResponse;
            }

            var result = rate.Save(_accountingRepository, false);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete a dividend rate
        /// </summary>
        /// <param name="securityId">Security ID</param>
        /// <param name="dividendDate">As Of Date for the dividend</param>
        /// <param name="accountingStandard">F or I</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("dividendrates")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteDividendRate(int securityId, DateTime dividendDate, string accountingStandard)
        {
            ISaveResult result;
            try
            {
                result = _accountingRepository.DeleteDividendRate(securityId, dividendDate, accountingStandard == "IFRS" ? "I" : "F");
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while deleting dividend rate");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while deleting dividend rate");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

#endregion

#region Volatility Rates
        /// <summary>
        /// Gets a list of volatility rates under a security
        /// </summary>
        /// <returns>List of volatility rates</returns>
        [HttpGet]
        [Route("volatilityrates")]
        [ResponseType(typeof(MetaData<List<VolatilityRateDTO>>))]
        [Trace]
        public HttpResponseMessage GetVolatilityRates()
        {
            var rates = _accountingRepository.GetVolatilityRatesList(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<VolatilityRateDTO>>(rates);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets details of a voaltility rate
        /// </summary>
        /// <param name="securityId"></param>
        /// <param name="asOfDate"></param>
        /// <returns>Volatility Rate</returns>
        [HttpGet]
        [Route("volatilityrates/{id}")]
        [ResponseType(typeof(MetaData<VolatilityRateDTO>))]
        [Trace]
        public HttpResponseMessage GetVolatilityRate(int securityId, DateTime asOfDate)
        {
            var rate = _accountingRepository.GetVolatilityRate(securityId, asOfDate);
            var dto = Mapper.Map<VolatilityRateDTO>(rate);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Calculate statistical volatilty rate
        /// </summary>
        /// <param name="values">Values used to calculate statistical volatility</param>
        /// <returns></returns>
        [HttpPost]
        [Route("volatilityrates/calculatestatisticalvolatility")]
        [ResponseType(typeof(ICalculationResult))]
        [Trace]
        public HttpResponseMessage CalculateStatisticalVolatility(StatisticalVolatilityRateCalculationValuesDTO values)
        {
            ICalculationResult result;
            StatisticalVolatilityRateCalculationValues calculationValues;
            try
            {
                calculationValues = Mapper.Map<StatisticalVolatilityRateCalculationValues>(values);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to values");
                var errResult = new StatisticalVolatilityCalculationResult();
                errResult.Errors.Add("Error trying to calculate statistical volatility.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            result = calculationValues.Calculate(_accountingRepository);
            if (result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Create a volatility rate
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("volatilityrates")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage SaveVolatilityRate(VolatilityRateDTO model)
        {
            VolatilityRate rate;
            try
            {
                rate = Mapper.Map<VolatilityRate>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map volatility rate");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error saving volatility rate");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            var result = rate.Save(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update a volatility rate
        /// </summary>
        /// <param name="model">Volatility rate details</param>
        /// <param name="id">Primary key</param>
        /// <returns></returns>
        [HttpPut]
        [Route("volatilityrates/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateVolatilityRate(VolatilityRateDTO model, int id)
        {
            VolatilityRate rate;
            try
            {
                rate = Mapper.Map<VolatilityRate>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map volatility rate");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error saving volatility rate");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            var result = rate.Save(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete a volatility rate
        /// </summary>
        /// <param name="id">Id of the volatility rate to delete</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("volatilityrates/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteVolatilityRate(int id)
        {
            ISaveResult result;

            try
            {
                result = _accountingRepository.DeleteVolatilityRate(id);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while deleting volatilty");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to delete volatility rate.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

#endregion

#region Peer Group Volatilities
        /// <summary>
        /// Gets a list peer group volatilities for a company
        /// </summary>
        /// <returns>List of Peer group volatilities</returns>
        [HttpGet]
        [Route("peergroupvolatilities")]
        [ResponseType(typeof(MetaData<List<PeerGroupVolatilityDTO>>))]
        [Trace]
        public HttpResponseMessage GetPeerGroupVolatilityRates()
        {
            var rates = _accountingRepository.GetPeerGroupVolatilitiesList(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<PeerGroupVolatilityDTO>>(rates);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Create peer group volatility
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("peergroupvolatilities")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreatePeerGroupVolatility(PeerGroupVolatilityDTO model)
        {
            PeerGroupVolatility volatility;
            try
            {
                volatility = Mapper.Map<PeerGroupVolatility>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error creating Peer Group Volatility Calculation");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating Peer Group Volatility Calculation");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            volatility.CompanyId = SessionVars.CompanyID;
            var result = volatility.Save(_accountingRepository, SessionVars.UserID, SessionVars.SessionID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update peer group volatility
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("peergroupvolatilities")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePeerGroupVolatility(PeerGroupVolatilityDTO model)
        {
            PeerGroupVolatility volatility;
            try
            {
                volatility = Mapper.Map<PeerGroupVolatility>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error updating Peer Group Volatility Calculation");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating Peer Group Volatility Calculation");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            volatility.CompanyId = SessionVars.CompanyID;
            var result = volatility.Save(_accountingRepository, SessionVars.UserID, SessionVars.SessionID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// get peer group volatility detail
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("peergroupvolatilities/{id}")]
        [ResponseType(typeof(PeerGroupVolatilityDTO))]
        [Trace]
        public HttpResponseMessage GetPeerGroupVolatilityDetail(int id)
        {

            var bo = _accountingRepository.GetPeerGroupVolatility(SessionVars.CompanyID, id);
            var dto = Mapper.Map<PeerGroupVolatilityDTO>(bo);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Delete peer group volatility calculation
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("peergroupvolatilities/{id}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeletePeerGroupVolatility(int id)
        {
            ISaveResult result;
            try
            {
                result = _accountingRepository.DeletePeerGroupCalculation(id, SessionVars.CompanyID);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error trying to delete Peer Group Volatility");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error deleting Peer Group Volatility Calculation");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            if (result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Get PeerGroupProfiles
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("peergroupvolatilities/peergroupprofile")]
        [ResponseType(typeof(MetaData<List<PeerGroupProfileDTO>>))]
        [Trace]
        public HttpResponseMessage GetPeerGroupProfile()
        {
            var profiles = _accountingRepository.GetPeerGroupProfile(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<PeerGroupProfileDTO>>(profiles);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Update Peer group profile
        /// </summary>
        /// <param name="model">peer group profile details</param>
        /// <returns></returns>
        [HttpPut]
        [Route("peergroupvolatilities/peergroupprofile")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePeerGroupProfile(PeerGroupProfileDTO model)
        {
            PeerGroupProfile profile;
            try
            {
                profile = Mapper.Map<PeerGroupProfile>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to save peer group profile");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to save peer group profile");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            profile.CompanyId = SessionVars.CompanyID;
            var result = profile.Save(_accountingRepository, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("peergroupvolatilities/peergroupprofile/addticker")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage AddProfileTicker(PeerGroupCalcTickerDTO model)
        {
            PeerGroupCalcTicker ticker;
            try
            {
                ticker = Mapper.Map<PeerGroupCalcTicker>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map ticker");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to add ticker");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = ticker.AddTicker(_accountingRepository, SessionVars.CompanyID, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete Ticker
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("peergroupvolatilities/peergroupprofile/{id}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeletePeerGroupProfileTicker(int id)
        {
            ISaveResult result;
            try
            {
                result = _accountingRepository.RemoveTicker(SessionVars.CompanyID, id);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error trying to delete Peer Group Profile Ticker");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error deleting peer group profile ticker");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            if (result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Get prices used for a peer group volatility calculation
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("peergroupvolatilities/{id}/prices")]
        [ResponseType(typeof(MetaData<List<PeerGroupTickerPriceDTO>>))]
        [Trace]
        public HttpResponseMessage GetPeerGroupVolatilityTickerPrices(int id)
        {
            var prices = _accountingRepository.GetPeerGroupTickerPrices(id);
            var dtos = Mapper.Map<List<PeerGroupTickerPriceDTO>>(prices);
            return Request.CreateResponseMessage(dtos);
        }
        #endregion


        #region Analytics Performance Factor

        /// <summary>
        /// Get list of Analytics Performance Factors
        /// </summary>
        /// <returns>List of Analytics Performance Factors</returns>
        [HttpGet]
        [Route("analyticsperformancefactors")]
        [ResponseType(typeof(MetaData<List<AnalyticsPerformanceFactorDTO>>))]
        [Trace]
        public HttpResponseMessage GetAnalyticsPerformanceFactors()
        {
            var perfFactors = _accountingRepository.GetAnalyticsPerformanceFactorsList(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<AnalyticsPerformanceFactorDTO>>(perfFactors);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets details of an Analytics Performance Factor
        /// </summary>
        /// <param name="AnalyticsPerformanceFactorId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("analyticsperformancefactors/{id}")]
        [ResponseType(typeof(MetaData<AnalyticsPerformanceFactorDTO>))]
        [Trace]
        public HttpResponseMessage GetAnalyticsPerformanceFactor(int AnalyticsPerformanceFactorId)
        {
            var factor = _accountingRepository.GetAnalyticsPerformanceFactor(SessionVars.CompanyID, AnalyticsPerformanceFactorId);
            var dto = Mapper.Map<AnalyticsPerformanceFactorDTO>(factor);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Create an Analytics Performance Factor
        /// </summary>
        /// <param name="model">Analytics Performance Factor</param>
        /// <returns></returns>
        [HttpPost]
        [Route("analyticsperformancefactors")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateAnalyticsPerformanceFactor(AnalyticsPerformanceFactorDTO model)
        {
            AnalyticsPerformanceFactor factor;
            try
            {
                factor = Mapper.Map<AnalyticsPerformanceFactor>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map from DTO");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save vest factor");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            factor.CompanyId = SessionVars.CompanyID;
            var result = factor.Save(_accountingRepository, _accValidationRepository); //if vest factor id (PK) is 0 then create a new vest factor.

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update an Analytics Performance Factor
        /// </summary>
        /// <param name="model">Analytics Performance Factor</param>
        /// <param name="id">primary key</param>
        /// <returns></returns>
        [HttpPut]
        [Route("analyticsperformancefactors/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateAnalyticsPerformanceFactor(AnalyticsPerformanceFactorDTO model, int id)
        {
            AnalyticsPerformanceFactor factor;
            try
            {
                factor = Mapper.Map<AnalyticsPerformanceFactor>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map from DTO");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save vest factor");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            factor.CompanyId = SessionVars.CompanyID;
            var result = factor.Save(_accountingRepository, _accValidationRepository); //if vest factor id (PK) is 0 then create a new vest factor.

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete an Analytics Performance Factor
        /// </summary>
        /// <param name="id">Primary Key of Analytics Performance Factor to be deleted</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("analyticsperformancefactors/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteAnalyticsPerformanceFactor(int id)
        {
            var result = _accountingRepository.DeleteAnalyticsPerformanceFactor(id);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        #endregion

        #region EVF Performance Factor

        /// <summary>
        /// Get list of Expected Vest Factor Performance Factors
        /// </summary>
        /// <returns>List of EVF Performance Factors</returns>
        [HttpGet]
        [Route("expectedvestfactors")]
        [ResponseType(typeof(MetaData<List<EVFPerformanceFactorDTO>>))]
        [Trace]
        public HttpResponseMessage GetEVFPerformanceFactors(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ?? new Dictionary<string, List<string>>();

            var perfFactors = _accountingRepository.GetEvfPerformanceFactorsList(SessionVars.CompanyID, pageSize, page, deserializedFilters, sortDto?.SortColumn, sortDto?.SortDescending ?? true);
            var count = _accountingRepository.GetEVFPerformanceFactorsListCount(SessionVars.CompanyID, deserializedFilters);
            var dtos = Mapper.Map<List<EVFPerformanceFactorDTO>>(perfFactors);
            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Gets details of a Expected Vest Factor Performance factor
        /// </summary>
        /// <param name="EVFPerformanceId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("expectedvestfactors/{id}")]
        [ResponseType(typeof(MetaData<EVFPerformanceFactorDTO>))]
        [Trace]
        public HttpResponseMessage GetEVFPerformanceFactor(int EVFPerformanceId)
        {
            var factor = _accountingRepository.GetEvfPerformanceFactor(SessionVars.CompanyID, EVFPerformanceId);
            var dto = Mapper.Map<EVFPerformanceFactorDTO>(factor);
            var response = Request.CreateResponse(dto);
            return response;
            //return GetResponse<EVFPerformanceFactorDTO>(() => { return _accountingRepository.GetEvfPerformanceFactor(SessionVars.CompanyID, EVFPerformanceId); });
        }

        /// <summary>
        /// Create a vest factor
        /// </summary>
        /// <param name="model">Vest factor details</param>
        /// <returns></returns>
        [HttpPost]
        [Route("expectedvestfactors")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateEVFPerformanceFactor(EVFPerformanceFactorDTO model)
        {
            EVFPerformanceFactor factor;
            try
            {
                factor = Mapper.Map<EVFPerformanceFactor>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map from DTO");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save vest factor");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            factor.CompanyId = SessionVars.CompanyID;
            var result = factor.Save(_accountingRepository, _accValidationRepository,SessionVars.UserID); //if vest factor id (PK) is 0 then create a new vest factor.

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update a vest factor
        /// </summary>
        /// <param name="model">Vest factor details</param>
        /// <param name="id">primary key</param>
        /// <returns></returns>
        [HttpPut]
        [Route("expectedvestfactors/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateEVFPerformanceFactor(EVFPerformanceFactorDTO model, int id)
        {
            EVFPerformanceFactor factor;
            try
            {
                factor = Mapper.Map<EVFPerformanceFactor>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map from DTO");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save vest factor");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            factor.CompanyId = SessionVars.CompanyID;
            var result = factor.Save(_accountingRepository, _accValidationRepository,SessionVars.UserID); //if vest factor id (PK) is 0 then create a new vest factor.

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete an Expected vest factor - performance factor
        /// </summary>
        /// <param name="id">Primary Key of vest factor to be deleted</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("expectedvestfactors/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEVFPerformanceFactor(int id)
        {
            var result = _accountingRepository.DeleteEVFPerformanceFactor(id);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

#endregion

#region Expected Performance Factors
        /// <summary>
        /// Gets a list of Expected Performance Factors
        /// </summary>
        /// <returns> List of Expected Performance Factors </returns>
        [HttpGet]
        [Route("expectedperformancefactors")]
        [ResponseType(typeof(MetaData<List<ExpectedPerformanceFactorDTO>>))]
        [Trace]
        public HttpResponseMessage GetExpectedVestPerformanceFactors(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ?? new Dictionary<string, List<string>>();

            var factors = _accountingRepository.GetExpectedPerformanceFactorsList(SessionVars.CompanyID, pageSize, page, deserializedFilters, sortDto?.SortColumn, sortDto?.SortDescending ?? true);
            var count = _accountingRepository.GetEPFPerformanceFactorsListCount(SessionVars.CompanyID, deserializedFilters);
            var dtos = Mapper.Map<List<ExpectedPerformanceFactorDTO>>(factors);
            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Get details of an Expected Performance Factor
        /// </summary>
        /// <param name="performanceFactorId">PK</param>
        /// <returns></returns>
        [HttpGet]
        [Route("expectedperformancefactors/{id}")]
        [ResponseType(typeof(MetaData<ExpectedPerformanceFactorDTO>))]
        [Trace]
        public HttpResponseMessage GetExpectedVestPerformanceFactor(int performanceFactorId)
        {
            var factor = _accountingRepository.GetExpectedPerformanceFactor(SessionVars.CompanyID, performanceFactorId);
            var dto = Mapper.Map<ExpectedPerformanceFactorDTO>(factor);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Create or update expected performance factor
        /// </summary>
        /// <param name="model">Performance factor details</param>
        /// <returns></returns>
        [HttpPost]
        [Route("expectedperformancefactors")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateExpectedPerformanceFactor(ExpectedPerformanceFactorDTO model)
        {
            ExpectedPerformanceFactor factor;
            try
            {
                factor = Mapper.Map<ExpectedPerformanceFactor>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to expected performance factor");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error trying to save expected performance factor");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            factor.CompanyId = SessionVars.CompanyID;
            var result = factor.Save(_accountingRepository, _accValidationRepository, SessionVars.UserID);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update expected performance factor
        /// </summary>
        /// <param name="model">Performance factor details</param>
        /// <param name="id">Primary key</param>
        /// <returns></returns>
        [HttpPut]
        [Route("expectedperformancefactors/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateExpectedPerformanceFactor(ExpectedPerformanceFactorDTO model, int id)
        {
            ExpectedPerformanceFactor factor;
            try
            {
                factor = Mapper.Map<ExpectedPerformanceFactor>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to expected performance factor");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error trying to save expected performance factor");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            factor.CompanyId = SessionVars.CompanyID;
            var result = factor.Save(_accountingRepository, _accValidationRepository, SessionVars.UserID);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete ane Expected Performance Factor
        /// </summary>
        /// <param name="id">Primary Key of expected performance factor to be deleted</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("expectedperformancefactors/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteExpectedPerformanceFactor(int id)
        {
            ISaveResult result;
            try
            {
                result = _accountingRepository.DeleteExpectedPerformanceFactor(id);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected Error while trying to delete expected performance factor");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to delete expected performance factor");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }
#endregion

#region Performance Flags
        /// <summary>
        /// Get a list of performance flags
        /// </summary>
        /// <returns>a list of performance flag dtos</returns>
        [HttpGet]
        [Route("performanceflags")]
        [ResponseType(typeof(MetaData<List<PerformanceFlagsDto>>))]
        [Trace]
        public HttpResponseMessage GetPerformanceFlags()
        {
            var flags = _accountingRepository.GetExpectedPerformanceFlagsList(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<PerformanceFlagsDto>>(flags);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get details of a single performance flag
        /// </summary>
        /// <param name="id">Primary key of the performance flag</param>
        /// <returns></returns>
        [HttpGet]
        [Route("performanceflags/{id}")]
        [ResponseType(typeof(PerformanceFlagsDto))]
        [Trace]
        public HttpResponseMessage GetPerformanceFlag(int id)
        {
            var flag = _accountingRepository.GetExpectedPerformanceFlag(SessionVars.CompanyID, id);
            var dto = Mapper.Map<PerformanceFlagsDto>(flag);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Create a performance flag
        /// </summary>
        /// <param name="model">performance flag details</param>
        /// <returns></returns>
        [HttpPost]
        [Route("performanceflags")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage SavePerformanceFlag(PerformanceFlagsDto model)
        {
            PerformanceFlag flag = new PerformanceFlag();
            try
            {
                flag = Mapper.Map<PerformanceFlag>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map performance flag from the dto");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while saving performance flag");
            }

            flag.CompanyId = SessionVars.CompanyID;
            var result = flag.Save(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update a performance flag
        /// </summary>
        /// <param name="model">performance flag details</param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("performanceflags/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdatePerformanceFlag(PerformanceFlagsDto model, int id)
        {
            PerformanceFlag flag = new PerformanceFlag();
            try
            {
                flag = Mapper.Map<PerformanceFlag>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map performance flag from the dto");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while saving performance flag");
            }

            flag.CompanyId = SessionVars.CompanyID;
            var result = flag.Save(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete a performance flag
        /// </summary>
        /// <param name="id">Primary key of performance flag to delete</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("performanceflags/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeletePerformanceFlag(int id)
        {
            ISaveResult result;
            try
            {
                result = _accountingRepository.DeletePerformanceFlag(id);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while trying to delete performance flag");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to delete performance flag");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        #endregion

#region Accounting Setup

        /// <summary>
        /// get accounting setup details
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("setup")]
        [ResponseType(typeof(AccountingSetupDTO))]
        [Trace]
        public HttpResponseMessage GetSetupDetails()
        {
            var details = _accountingRepository.GetAccountingSetupDetails(SessionVars.CompanyID);
            var dtos = Mapper.Map<AccountingSetupDTO>(details);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Save Accounting setup details
        /// </summary>
        /// <param name="model">accounting setup details</param>
        /// <returns></returns>
        [HttpPut]
        [Route("setup")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage SaveAccountingSetup(AccountingSetupDTO model)
        {
            AccountingSetup details;
            try
            {
                details = Mapper.Map<AccountingSetup>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map accounting details from DTO");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save the setup");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = details.Save(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

#endregion

#region Tax Entity Setup

        /// <summary>
        /// Get TaxRateDriver and List.
        /// </summary>
        /// <returns>TaxRateDriverDTO</returns>
        [HttpGet]
        [Route("taxentities/taxratedriver")]
        [ResponseType(typeof(TaxRateDriverDTO))]
        [Trace]
        public HttpResponseMessage GetTaxRateDriver()
        {
            var driver = _accountingRepository.GetTaxRateDriver(SessionVars.CompanyID);
            return Request.CreateResponseMessage(driver);
        }

        /// <summary>
        /// Set TaxRateDriver.
        /// </summary>
        /// <returns>TaxRateDriverDTO</returns>
        [HttpPost]
        [Route("taxentities/taxratedriver/{id}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SetTaxRateDriver(int id)
        {
            var result = _accountingRepository.SetTaxRateDriver(id, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponseMessage(result);
        }

        /// <summary>
        /// Get a list of fiscal periods for a company.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("taxentities")]
        [ResponseType(typeof(MetaData<List<TaxEntityDTO>>))]
        [Trace]
        public HttpResponseMessage GetTaxEntities()
        {
            var taxEntities = _accountingRepository.GetTaxEntities(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<TaxEntityDTO>>(taxEntities);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get details of a single fiscal period
        /// </summary>
        /// <param name="id">Primary key of fiscal period</param>
        /// <returns></returns>
        [HttpGet]
        [Route("taxentities/{id}")]
        [ResponseType(typeof(TaxEntityDTO))]
        [Trace]
        public HttpResponseMessage GetTaxEntity(int id)
        {
            var taxEntity = _accountingRepository.GetTaxEntity(SessionVars.CompanyID, id);
            var dto = Mapper.Map<TaxEntityDTO>(taxEntity);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Return a list of tax entity rates for a tax entity
        /// </summary>
        /// <param name="id">tax entity id</param>
        /// <returns></returns>
        [HttpGet]
        [Route("taxentities/{id}/taxentityrates")]
        [ResponseType(typeof(MetaData<List<TaxEntityRateDTO>>))]
        [Trace]
        public HttpResponseMessage GetTaxEntityRates(int id)
        {
            var taxEntities = _accountingRepository.GetTaxEntityRates(id);
            var dtos = Mapper.Map<List<TaxEntityRateDTO>>(taxEntities);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Create tax entity rate 
        /// </summary>
        /// <param name="model">Details of tax entity rate</param>
        /// <returns></returns>
        [HttpPost]
        [Route("taxentities/{id}/taxentityrates")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateTaxEntityRate(TaxEntityRateDTO model)
        {
            TaxEntityRate taxEntityRate;
            try
            {
                taxEntityRate = Mapper.Map<TaxEntityRate>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to tax entity rate from DTO");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save tax entity.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            taxEntityRate.LastModUserId = SessionVars.UserID;
            var result = taxEntityRate.Create(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update tax entity rate 
        /// </summary>
        /// <param name="model">Details of tax entity rate</param>
        /// <returns></returns>
        [HttpPut]
        [Route("taxentities/{id}/taxentityrates")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateTaxEntityRate(TaxEntityRateDTO model)
        {
            TaxEntityRate taxEntityRate;
            try
            {
                taxEntityRate = Mapper.Map<TaxEntityRate>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to tax entity rate from DTO");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save tax entity.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            taxEntityRate.LastModUserId = SessionVars.UserID;
            var result = taxEntityRate.Update(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete tax entity rate
        /// </summary>
        /// <param name="id">id of parent tax entity</param>
        /// <param name="asOfDate">tax entity rate asOfDate</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("taxentities/{id}/taxentityrates")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTaxEntityRate(int id, DateTime asOfDate)
        {
            ISaveResult result;
            try
            {
                result = _accountingRepository.DeleteTaxEntityRate(id, asOfDate);
            }
            catch (Exception ex) 
            {
                log.Error(ex, "Unexpected error while trying to delete tax entity rate.");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to delete tax entity rate");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Create tax entity
        /// </summary>
        /// <param name="model">Tax entity details</param>
        /// <returns></returns>
        [HttpPost]
        [Route("taxentities")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateTaxEntity(TaxEntityDTO model)
        {
            TaxEntity taxEntity;
            try
            {
                taxEntity = Mapper.Map<TaxEntity>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to tax entity from dto");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save tax entity.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            taxEntity.companyId = SessionVars.CompanyID;
            taxEntity.LastModUserId = SessionVars.UserID;
            var result = taxEntity.Save(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update tax entity
        /// </summary>
        /// <param name="model">Tax entity details</param>
        /// <returns></returns>
        [HttpPut]
        [Route("taxentities")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateTaxEntity(TaxEntityDTO model)
        {
            TaxEntity taxEntity;
            try
            {
                taxEntity = Mapper.Map<TaxEntity>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to tax entity from dto");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save tax entity.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            taxEntity.companyId = SessionVars.CompanyID;
            taxEntity.LastModUserId = SessionVars.UserID;
            var result = taxEntity.Save(_accountingRepository);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete Tax entity
        /// </summary>
        /// <param name="id">primary key of tax entity to be delted</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("taxentities/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteTaxEntity(int id)
        {
            ISaveResult result;
            try
            {
                result = _accountingRepository.DeleteTaxEntity(id);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while trying to delete tax entity");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to delete entity");
                return Request.CreateResponse(errResult);
            }

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }
#endregion

#region Fiscal Periods
        /// <summary>
        /// Get a list of fiscal periods for a company.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("fiscalperiods")]
        [ResponseType(typeof(MetaData<List<FiscalPeriodDTO>>))]
        [Trace]
        public HttpResponseMessage GetFiscalPeriods()
        {
            var fiscalPeriods = _accountingRepository.GetFiscalPeriods(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<FiscalPeriodDTO>>(fiscalPeriods);
            var response =  Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get details of a single fiscal period
        /// </summary>
        /// <param name="id">Primary key of fiscal period</param>
        /// <returns></returns>
        [HttpGet]
        [Route("fiscalperiods/{id}")]
        [ResponseType(typeof(FiscalPeriodDTO))]
        [Trace]
        public HttpResponseMessage GetFiscalPeriod(int id)
        {
            var fiscalPeriod = _accountingRepository.GetFiscalPeriod(SessionVars.CompanyID, id);
            var dto = Mapper.Map<FiscalPeriodDTO>(fiscalPeriod);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Create fiscal period
        /// </summary>
        /// <param name="model">Fiscal period details</param>
        /// <returns></returns>
        [HttpPost]
        [Route("fiscalperiods")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateFiscalPeriod(FiscalPeriodDTO model)
        {
            FiscalPeriod fiscalPeriod;
            try
            {
                fiscalPeriod = Mapper.Map<FiscalPeriod>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to fiscal period from dto");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save fiscal period.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            fiscalPeriod.CompanyId = SessionVars.CompanyID;
            var result = fiscalPeriod.Save(_accountingRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update fiscal period
        /// </summary>
        /// <param name="model">Fiscal period details</param>
        /// <returns></returns>
        [HttpPut]
        [Route("fiscalperiods")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage UpdateFiscalPeriod(FiscalPeriodDTO model)
        {
            FiscalPeriod fiscalPeriod;
            try
            {
                fiscalPeriod = Mapper.Map<FiscalPeriod>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to fiscal period from dto");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save fiscal period.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            fiscalPeriod.CompanyId = SessionVars.CompanyID;
            var result = fiscalPeriod.Save(_accountingRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }


        /// <summary>
        /// Delete Fiscal Period
        /// </summary>
        /// <param name="id">primary key of fiscal period to be delted</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("fiscalperiods/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage DeleteFiscalPeriod(int id)
        {
            ISaveResult result;
            try
            {
                result = _accountingRepository.DeleteFiscalPeriod(id);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while trying to delete fiscal period");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to delete fiscal period");
                return Request.CreateResponse(errResult);
            }

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }
        #endregion

#region Recharge Details
        
        /// <summary>
        /// Get Exercise Market Values
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("rechargedetails/exercisemarketvalues")]
        [ResponseType(typeof(MetaData<List<ExerciseMarketValueDTO>>))]
        [Trace]
        public HttpResponseMessage GetExerciseMarketValues(int pageNum, int pageSize, [FromUri]string filters = "", [FromUri]string sort = "")
        {
            List<ExerciseMarketValueDTO> dtos;
            var count = 0;

            try
            {
                var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                          new Dictionary<string, List<string>>();

                var deserializedSort = JsonConvert.DeserializeObject<SortDTO>(sort) ??
                                       new SortDTO { SortColumn = "EFFECTIVEDATE", SortDescending = true };
                
                // validate paging inputs
                var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
                if (pageNum < 1) pageNum = 1;
                if (pageSize > maxPageSize) pageSize = maxPageSize;

                var tuple = _accountingRepository.GetExerciseMarketValues(SessionVars.CompanyID, pageSize, pageNum,
                    deserializedFilters, deserializedSort.SortColumn, deserializedSort.SortDescending);

                count = tuple.Item1;
                var exerciseMarketValues = tuple.Item2;

                dtos = Mapper.Map<List<ExerciseMarketValueDTO>>(exerciseMarketValues);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to get Exercise Market Values");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to retrieve Exercise Market Values.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return Request.CreateResponseMessage(dtos, count);
        }

        /// <summary>
        /// Get Exercise Market Value Countries
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("rechargedetails/exercisemarketvalues/countries")]
        [ResponseType(typeof(Dictionary<string, string>))]
        [Trace]
        public HttpResponseMessage GetEmvCountries()
        {
            var countries = _accountingRepository.GetEmvCountries(SessionVars.CompanyID);
            return Request.CreateResponse(HttpStatusCode.OK, new {countries});
        }

        /// <summary>
        /// Save or Update an Exercise Market Value assignment
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("rechargedetails/exercisemarketvalues/save/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SaveExerciseMarketValue(int id, ExerciseMarketValueDTO dto)
        {
            ExerciseMarketValue emv;

            try
            {
                emv = Mapper.Map<ExerciseMarketValue>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping exercise market value dto to domain");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping exercise market value dto to domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = emv.Save(SessionVars.CompanyID, _accountingRepository);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete an Exercise Market Value assignment
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("rechargedetails/exercisemarketvalues/delete/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteExerciseMarketValue(int id)
        {
            var result = _accountingRepository.DeleteExerciseMarketValue(id);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }
        
        /// <summary>
        /// Get Legal Entities
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("rechargedetails/legalentities")]
        [Trace]
        public HttpResponseMessage GetLegalEntities()
        {
            List<LegalEntityDTO> allDtos;
            List<LegalEntityDTO> rechargeDtos;

            try
            {
                var allLegalEntities = _accountingRepository.GetAllLegalEntities(SessionVars.CompanyID);
                var rechargeLegalEntities = _accountingRepository.GetEligibleLegalEntities(SessionVars.CompanyID);

                allDtos = Mapper.Map<List<LegalEntityDTO>>(allLegalEntities);
                rechargeDtos = Mapper.Map<List<LegalEntityDTO>>(rechargeLegalEntities);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to get Legal Entities");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to retrieve Legal Entities.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return Request.CreateResponse(HttpStatusCode.OK, new {legalEntities = allDtos, eligibleLegalEntities = rechargeDtos});
        }

        /// <summary>
        /// Update Legal Entity status
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("rechargedetails/legalentities/save/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateLegalEntityStatus(int id, LegalEntityDTO dto)
        {
            LegalEntity entity;

            try
            {
                entity = Mapper.Map<LegalEntity>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping legal entity dto to domain");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping legal entity dto to domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }


            var result = entity.Save(SessionVars.CompanyID, _accountingRepository);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Get Country Rules
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("rechargedetails/countryrules")]
        [ResponseType(typeof(MetaData<List<CountryRuleDTO>>))]
        [Trace]
        public HttpResponseMessage GetCountryRules()
        {
            List<CountryRuleDTO> dtos;

            try
            {
                var countryRules = _accountingRepository.GetCountryRules(SessionVars.CompanyID);
                dtos = Mapper.Map<List<CountryRuleDTO>>(countryRules);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to get Country Rules");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to retrieve Country Rules.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return Request.CreateResponseMessage(dtos, dtos.Count);
        }

        /// <summary>
        /// Get Taxable Gain Rules
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("rechargedetails/countryrules/taxationrules")]
        [ResponseType(typeof(Dictionary<string, string>))]
        [Trace]
        public HttpResponseMessage GetTaxationRules()
        {
            var rules = _accountingRepository.GetTaxationRules();
            return Request.CreateResponse(HttpStatusCode.OK, new { rules });
        }

        /// <summary>
        /// Save or Update a Country Rule
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("rechargedetails/countryrules/save/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SaveCountryRule(int id, CountryRuleDTO dto)
        {
            CountryRule rule;

            try
            {
                rule = Mapper.Map<CountryRule>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping country rule dto to domain");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping country rule dto to domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = rule.Save(SessionVars.CompanyID, _accountingRepository);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete a Country Rule
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("rechargedetails/countryrules/delete/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteCountryRule(int id)
        {
            var result = _accountingRepository.DeleteCountryRule(id);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        #endregion

        #region Period End Close (snapshot)

        [HttpGet]
        [Route("PeriodEndClose")]
        [ResponseType(typeof(MetaData<List<PeriodEndCloseDto>>))]
        [Trace]
        public HttpResponseMessage GetPeriodEndCloseList()
        {
            var boList = _accountingRepository.GetPeriodEndCloseList(SessionVars.CompanyID, false);
            var dtos = Mapper.Map<List<PeriodEndCloseDto>>(boList);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        [HttpGet]
        [Route("PrevPeriodEndClose/{periodEndCloseId}")]
        [ResponseType(typeof(MetaData<List<FiscalPeriodDTO>>))]
        [Trace]
        public HttpResponseMessage GeNextFiscalPeriod(int periodEndCloseId)
        {
            var bo = _accountingRepository.GetNextFiscalPeriod(periodEndCloseId, SessionVars.CompanyID);
            var dto = Mapper.Map<List<FiscalPeriodDTO>>(bo);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        [HttpPost]
        [Route("PeriodEndClose")]
        [ResponseType(typeof(int))]
        [Trace]
        public HttpResponseMessage CreatePeriodEndClose(PeriodEndCloseDto periodEndCloseDto)
        {
            PeriodEndClose periodEndClose;
            try
            {
                periodEndClose = Mapper.Map<PeriodEndClose>(periodEndCloseDto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to fiscal period from dto");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save fiscal period.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            periodEndClose.CompanyId = SessionVars.CompanyID;
            periodEndClose.CreatedBy = SessionVars.LoginID;
            var result = periodEndClose.Save(_accountingRepository, periodEndCloseDto.FiscalPeriodId);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpPut]
        [Route("PeriodEndClose/{id}")]
        [ResponseType(typeof(int))]
        [Trace]
        public HttpResponseMessage ReportPeriodEndClose(int id, PeriodEndCloseDto newFiscalPeriodDto)
        {
            var bo = _accountingRepository.GetPeriodEndCloseOrDefault(id);
            if (bo == null)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, id);
            }

            var result = bo.SetReported(_accountingRepository, newFiscalPeriodDto.Reported);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpDelete]
        [Route("PeriodEndClose/{id}")]
        [ResponseType(typeof(int))]
        [Trace]
        public HttpResponseMessage ToggleActivePeriodEndClose(int id)
        {
            var bo = _accountingRepository.GetPeriodEndCloseOrDefault(id);
            if (bo == null)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, id);
            }

            var result = bo.ToggleActive(_accountingRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpDelete]
        [Route("PeriodEndClose/remove/{id}")]
        [ResponseType(typeof(int))]
        [Trace]
        public HttpResponseMessage RemovePeriodEndClose(int id)
        {
            var bo = _accountingRepository.GetPeriodEndCloseOrDefault(id);
            if (bo == null)
            {
                return Request.CreateResponse(HttpStatusCode.OK);
            }

            var result = bo.RemovePeriodEndClose(_accountingRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        #endregion

        #region LOCKDOWN

        [HttpGet]
        [Route("LockDown/{periodEndCloseId}")]
        [ResponseType(typeof(MetaData<List<LockDownDto>>))]
        [Trace]
        public HttpResponseMessage GetLockDownList(int periodEndCloseId)
        {
            var boList = _accountingRepository.GetLockDownList(periodEndCloseId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<LockDownDto>>(boList);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        [HttpGet]
        [Route("LockDown")]
        [ResponseType(typeof(MetaData<List<LockDownDto>>))]
        [Trace]
        public HttpResponseMessage GetLockDownList()
        {
            var boList = _accountingRepository.GetLockDownList(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<LockDownDto>>(boList);
            var response = Request.CreateResponseMessage(dtos.OrderBy(x => x.Id));
            return response;
        }

        [HttpPost]
        [Route("LockDown")]
        [ResponseType(typeof(int))]
        [Trace]
        public HttpResponseMessage CreateLockDown(LockDownDto lockdownDto)
        {
            LockDown lockDown;
            try
            {
                lockDown = Mapper.Map<LockDown>(lockdownDto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map to LockDown from dto");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while trying to save LockDown.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            lockDown.CompanyId = SessionVars.CompanyID;
            lockDown.CreatedBy = SessionVars.LoginID;

            var result = lockDown.Save(_accountingRepository);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpDelete]
        [Route("LockDown/{lockdownId}")]
        [ResponseType(typeof(int))]
        [Trace]
        public HttpResponseMessage DeleteLockDown(int lockdownId)
        {
            ISaveResult result = new SaveResult();
            try
            {
                result = _accountingRepository.DeleteLockDown(lockdownId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to delete LockDown");
                result.Errors.Add("Unable to delete LockDown");
            }

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        #endregion
    }
}
