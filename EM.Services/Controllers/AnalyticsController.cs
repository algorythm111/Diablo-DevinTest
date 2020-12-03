using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
using EM.BusinessLogic.CapControls;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.OutcomeAnalysis;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO;
using EM.DTO.Analytics;
using EM.DTO.CapControls;
using EM.Entities.Results;
using EM.Services.Helpers;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.CapControls.Interfaces;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Operates on objects/setting under analytics.
    /// </summary>
    [RoutePrefix("analytics")]
    public class AnalyticsController : BaseController
    {
        private readonly IAnalyticsRepository analyticsRepository;
        private readonly IAnalyticsValidationRepository validationRepo;
        private readonly IAnalyticsReportRepository analyticsReportRepository;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


        private int CompanyId
        {
            get
            {
                return SessionVars.ProxyCompanyID > 0
                    ? SessionVars.ProxyCompanyID
                    : SessionVars.CompanyID;
            }
        }

        private int UserId
        {
            get
            {
                return SessionVars.UserID;
            }
        }
        
        /// <summary>
        /// Default controller with dependency injection
        /// </summary>
        /// <param name="analyticsRepository"></param>
        /// <param name="validationRepo"></param>
        public AnalyticsController(IAnalyticsRepository analyticsRepository, IAnalyticsValidationRepository validationRepo, IAnalyticsReportRepository analyticsRepo)
        {
            this.analyticsRepository = analyticsRepository;
            this.validationRepo = validationRepo;
            this.analyticsReportRepository = analyticsRepo;
        }

        #region Outcome Scenario

        /// <summary>
        /// Get Outcome Scenario list
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("outcomeScenario")]
        [ResponseType(typeof(MetaData<List<OutcomeScenarioDTO>>))]
        [Transaction(Web=true)]
        public HttpResponseMessage GetOutcomeScenarioList()
        {
            var scenarios = analyticsRepository.GetOutcomeScenarioList(CompanyId);
            var dtos = Mapper.Map<List<OutcomeScenarioDTO>>(scenarios);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get Outcome Scenario details
        /// </summary>
        /// <returns></returns>
        /// <param name="scenarioId">Outcome Scenario Id</param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("outcomeScenario/{scenarioId:decimal}")]
        [ResponseType(typeof(OutcomeScenarioDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetOutcomeScenario(int scenarioId)
        {
            var scenario = analyticsRepository.GetOutcomeScenario(scenarioId, CompanyId);
            var dto = Mapper.Map<OutcomeScenarioDTO>(scenario);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Saves a new  Outcome Scenario
        /// </summary>
        /// <returns></returns>
        /// <param name="model">Outcome Scenario DTO</param>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("outcomeScenario")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateOutcomeScenario(OutcomeScenarioDTO model)
        {
            var bo = Mapper.Map<OutcomeScenario>(model);
            try
            {
                var result = this.analyticsRepository.CreateOutcomeScenario(bo, CompanyId, UserId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                log.Error("Error while saving a Outcome Scenario", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating Outcome Scenario.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Update existing  Outcome Scenario
        /// </summary>
        /// <param name="model">Outcome Scenario DTO</param>
        /// <param name="scenarioId">Outcome Scenario Id</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("outcomeScenario/{scenarioId:decimal}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateOutcomeScenario(OutcomeScenarioDTO model, decimal scenarioId)
        {
            var bo = Mapper.Map<OutcomeScenario>(model);
            try
            {
                var result = this.analyticsRepository.UpdateOutcomeScenario(scenarioId, bo, CompanyId, UserId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                log.Error("Error while saving a Outcome Scenario", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error updating Outcome Scenario.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Delete the Outcome Scenarios
        /// </summary>
        /// <param name="id">Outcome Scenario Ids</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("outcomeScenario")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteOutcomeScenarios([FromBody] decimal[] id)
        {
            try
            {
                var result = analyticsRepository.DeleteOutcomeScenarios(id, CompanyId, UserId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                log.Error("Error while deleting a Outcome Scenarios", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error deleting Outcome Scenarios.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Get dropdown options for Outcome Scenario
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("outcomescenario/options")]
        [ResponseType(typeof(OutcomeScenarioOptionsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetOutcomeScenarioOptions()
        {
            var options = analyticsRepository.GetOutcomeScenarioOptions(CompanyId);
            var dtos = Mapper.Map<OutcomeScenarioOptionsDTO>(options);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        #endregion

        #region Management Carve-Out

        /// <summary>
        /// Get management Carve-Out list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("carveouts")]
        [ResponseType(typeof(MetaData<List<ManagementCarveOutDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetManagementCarveOutList()
        {
            var accountingOptions = analyticsRepository.GetManagementCarveOutList(CompanyId);
            var dtos = Mapper.Map<List<ManagementCarveOutDTO>>(accountingOptions);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get Management Carve-Out details
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("carveout/{carveOutId:int}")]
        [ResponseType(typeof(ManagementCarveOutDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetManagementCarveOut(int carveOutId)
        {
            var security = analyticsRepository.GetManagementCarveOut(carveOutId);
            var dto = Mapper.Map<ManagementCarveOutDTO>(security);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Saves a new Management Carve-Out
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("carveout")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateManagementCarveOut(ManagementCarveOutDTO model)
        {
            var bo = Mapper.Map<ManagementCarveOut>(model);
            try
            {
                var result = bo.Save(analyticsRepository, validationRepo, CompanyId, UserId);
                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                log.Error("Error while saving a Management Carve-Out", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating Management Carve-Out.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }


        /// <summary>
        /// Saves a Management Carve-Out
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("carveout/{id:decimal}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateManagementCarveOut(decimal id, ManagementCarveOutDTO model)
        {
            var bo = Mapper.Map<ManagementCarveOut>(model);
            try
            {
                var result = bo.Save(analyticsRepository, validationRepo, CompanyId, UserId, id);
                if (!result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                }
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                log.Error("Error while saving a Management Carve-Out", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error updating Management Carve-Out.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Delete the Management Carve-Out
        /// </summary>
        /// <param name="id">Carve-Out Id</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("carveout/{id}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteManagementCarveOut(int id)
        {
            var result = analyticsRepository.DeleteManagementCarveOut(id, CompanyId);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        #endregion

        #region Carve-Outs Allocation

        /// <summary>
        /// Get flag if User has any Carve-Out
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("carveoutallocations/hasCarveOutManagement")]
        [ResponseType(typeof(MetaData<List<ManagementCarveOutDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage HasCarveOutManagement()
        {
            var hasCarveOutManagement = analyticsRepository.HasCarveOutManagement(CompanyId);
            var dto = new HasManagmentCarveOutDTO(hasCarveOutManagement);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Get management Carve-Out list
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("carveoutallocations/carveouts")]
        [ResponseType(typeof(MetaData<List<ManagementCarveOutDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCarveOutsForAllocationList()
        {
            var accountingOptions = analyticsRepository.GetCarveOutsForAllocationList(CompanyId);
            var dtos = Mapper.Map<List<ManagementCarveOutDTO>>(accountingOptions);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get Carve-Out Allocation list
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("carveoutallocations")]
        [ResponseType(typeof(MetaData<List<CarveOutAllocationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCarveOutAllocationList()
        {
            var carveOutAllocations = analyticsRepository.GetCarveOutAllocationList(CompanyId);
            var dtos = Mapper.Map<List<CarveOutAllocationDTO>>(carveOutAllocations);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get Carve-Out Allocation by Id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("carveoutallocations/{id:decimal}")]
        [ResponseType(typeof(MetaData<CarveOutAllocationDTO>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCarveOutAllocationById(decimal id)
        {
            var carveOutAllocation = analyticsRepository.GetCarveOutAllocationById(id, CompanyId);
            var dto = Mapper.Map<CarveOutAllocationDTO>(carveOutAllocation);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }


        /// <summary>
        /// Saves a new Carve-Out Allocations
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("carveoutallocations")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage CreateCarveOutAllocations(CarveOutAllocationDTO[] allocations)
        {
            var boList = new List<CarveOutAllocation>(allocations.Length);
            foreach (var allocation in allocations) {
                var bo = Mapper.Map<CarveOutAllocation>(allocation);
                boList.Add(bo);
            }
            try
            {
                var result = analyticsRepository.CreateCarveOutAllocations(boList, CompanyId, UserId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                log.Error("Error while saving a Carve-Out Allocations", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating Carve-Out Allocation.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Saves a new Carve-Out Allocations
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("carveoutallocations/{id}")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdateCarveOutAllocations(decimal id, CarveOutAllocationDTO allocation)
        {
            var bo = Mapper.Map<CarveOutAllocation>(allocation);
            try
            {
                var result = analyticsRepository.UpdateCarveOutAllocation(bo, CompanyId, UserId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                log.Error("Error while saving a Carve-Out Allocation", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error updating Carve-Out Allocation.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Validate new Carve-Out Allocations
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("carveoutallocations/validate")]
        [ResponseType(typeof(FluentValidation.Results.ValidationResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage ValidateCarveOutAllocations(CarveOutAllocationDTO[] allocations)
        {
            var boList = new List<CarveOutAllocation>(allocations.Length);
            foreach (var allocation in allocations)
            {
                var bo = Mapper.Map<CarveOutAllocation>(allocation);
                boList.Add(bo);
            }
            try
            {
                var result = analyticsRepository.ValidateCarveOutAllocations(boList, CompanyId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                log.Error("Error while saving a Carve-Out Allocations", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating Carve-Out Allocation.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Delete the Carve-Out Allocations
        /// </summary>
        /// <param name="id">Carve-Out Id</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("carveoutallocations")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeleteCarveOutAllocations([FromBody] decimal[] id)
        {
            try
            {
                var result = analyticsRepository.DeleteCarveOutAllocations(id, CompanyId, UserId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                log.Error("Error while deleting a Outcome Scenarios", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error updating Outcome Scenarios.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        #endregion

        #region Waterfall Analysis
        /// <summary>
        /// Get dropdown options for Run Waterfall Analysis
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("waterfallanalysisoptions")]
        [ResponseType(typeof(WaterfallAnalysisOptionsDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetWaterfallAnalysisOptions()
        {
            var waterfallAnalysisOptions = analyticsRepository.GetWaterfallAnalysisOptions(SessionVars.CompanyID);
            var dtos = Mapper.Map<WaterfallAnalysisOptionsDTO>(waterfallAnalysisOptions);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }
        #endregion

        # region Captable Analytics Reports
            /// <summary>
            /// Outcome Scenario Report passing scenarioId
            /// </summary>
            /// <returns></returns>
            /// <response code="200">OK</response>
            /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
            [HttpGet]
            [Route("outcomeScenarioReport/{scenarioId:int}")]
            [ResponseType(typeof(OutcomeScenarioReportResultDTO))]
            public HttpResponseMessage OutcomeScenarioReport(int scenarioId)
            {
                var osCalc = new OutcomeScenarioReportResult(SessionVars.CompanyID, scenarioId, analyticsReportRepository);               
                var dto = Mapper.Map<OutcomeScenarioReportResultDTO>(osCalc);
                var response = Request.CreateResponseMessage(dto);
                return response;
            }

        /// <summary>
        /// Outcome Scenario Report passing Enterprise Value and Exit Date
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        //[HttpGet]
        //[Route("outcomeScenarioReport/{scenarioId:int}")]
        //[ResponseType(typeof(OutcomeScenarioReportDTO))]
        //public HttpResponseMessage OutcomeScenarioReport(int enterpriseValue, date exitDate)
        //{
        //    var osCalc = new OutcomeScenarioReportResult(SessionVars.CompanyID, scenarioId, analyticsReportRepository);
        //    //osCalc.RunCalc(scenarioId, clientData);

        //    //var security = analyticsRepository.GetManagementCarveOut(carveOutId);
        //    var dto = Mapper.Map<OutcomeScenarioReportDTO>(osCalc);
        //    var response = Request.CreateResponseMessage(dto);
        //    return response;
        //}

            /// <summary>
            /// PIU Exit Report
            /// </summary>
            /// <returns></returns>
            /// <response code="200">OK</response>
            /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
            [HttpGet]
            [Route("PIUExitReport")]
            [ResponseType(typeof(PIUExitReportDTO))]
            [Transaction(Web = true)]
            public HttpResponseMessage PIUExitReport(IReportRequest req) //DateTime exitDate, bool summary
            {
                var report =  analyticsRepository.GetPIUExitReport(SessionVars.CompanyID,req.ExitDate,req.Summary);
                var dto = Mapper.Map<PIUExitReportDTO>(report);
                var response = Request.CreateResponseMessage(dto);
                return response;
            }
        #endregion
    }
}
