using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Users.Enums;
using EM.DTO;
using EM.DTO.Awards;
using EM.DTO.Common;
using EM.DTO.Communications;
using EM.DTO.Equityholders;
using EM.DTO.ESPP;
using EM.DTO.Workflow;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Services.Security;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.BusinessLogic.Equityholders;
using EM.Entities.Repositories;


namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("espp")]
    public class ESPPController : BaseController
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<ESPPController>();
        private readonly ICompanyRepository _companyRepository;
        private readonly IESPPDispositionsRepository _dispositionsRepository;
        private readonly IESPPEligibilityRepository _esppEligibilityRepository;
        private readonly IESPPEmployeeTransactionRepository _esppEmployeeTransactionRepository;
        private readonly IESPPEnrollmentRepository _esppEnrollmentRepository;
        private readonly IESPPEnrollmentPeriodRepository _esppEnrollmentPeriodRepository;
        private readonly IESPPEquityholderPayrollDataRepository _esppEquityholderPayrollDataRepository;
        private readonly IESPPForfeitureExpPercentRepository _esppForfeitureExpPercentRepository;
        private readonly IESPPOfferingPeriodsRepository _esppOfferingPeriodsRepository;
        private readonly IESPPParticipantPortalConfigRepository _esppParticipantPortalConfigRepository;
        private readonly IESPPPlansRepository _esppPlansRepository;
        private readonly IESPPPayrollElectionRepository _esppPayrollElectionRepository;
        private readonly IESPPPurchasePeriodRepository _esppPurchasePeriodRepository;
        private readonly IESPPPurchaseRepository _esppPurchaseRepository;
        private readonly IESPPRepository _esppRepository;
        private readonly IESPPValidationRepository _validationRepo;
        private readonly IESPPVolatilityRateRepository _esppVolatilityRateRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly IESPPTransactionsMoneyAmountRepository _esppTransactionsMoneyAmountRepository;
        private readonly IESPPNotificationPreferenceRepository _esppNotificationPreferenceRepository;
        private readonly ICommunicationRepository _communicationRepository;
        private readonly IWorkflowRepository _workflowRepository;
        private readonly IUserRepository _userRepository;
        private readonly MaskingHelper _maskingHelper;

        /// <summary>
        /// Default ctor
        /// </summary>
        /// <param name="companyRepository"></param>
        /// <param name="esppRepository"></param>
        /// <param name="esppPlansRepository"></param>
        /// <param name="esppOfferingPeriodsRepository"></param>
        /// <param name="validationRepository">Validation repository for ESPP</param>
        /// <param name="esppDispositionsRepository">Disposition repository for ESPP</param>
        /// <param name="esppVolatilityRateRepository">Volatility repository for ESPP</param>
        /// <param name="esppForfeitureExpPercentRepository">ForfeiturePercentage repository for ESPP</param>
        /// <param name="esppEquityholderPayrollDataRepository">Payroll repository for ESPP</param>
        /// <param name="esppParticipantPortalConfigRepository">Participant Portal repository for ESPP</param>
        /// <param name="esppEligibilityRepository">Eligibility repository for ESPP</param>
        /// <param name="esppEnrollmentRepository">Enrollment repository for ESPP</param>
        /// <param name="esppEnrollmentPeriodRepository">Enrollment period repository for ESPP</param>
        /// <param name="esppEmployeeTransactionRepository">Employee Transaction period repository for ESPP</param>
        /// <param name="esppPayrollElectionRepository">Payroll election repository for ESPP</param>
        /// <param name="esppPurchasePeriodRepository">Purchase period repository for ESPP</param>
        /// <param name="esppPurchaseRepository">Purchase repository for ESPP</param>
        /// <param name="equityHolderRepository">Equity holder repository</param>
        /// <param name="esppTransactionsMoneyAmountRepository">Equity holder repository</param>
        /// <param name="esppNotificationPreferenceRepository">Notification Preference repository for ESPP</param>
        /// <param name="communicationRepository">Communication repository</param>
        /// <param name="workflowRepository">Workflow repository</param>
        /// <param name="userRepository">Workflow repository</param>
        /// <param name="maskingHelper">Masking Helper</param>
        public ESPPController(ICompanyRepository companyRepository, IESPPRepository esppRepository, IESPPPlansRepository esppPlansRepository, IESPPOfferingPeriodsRepository esppOfferingPeriodsRepository,
            IESPPDispositionsRepository esppDispositionsRepository, IESPPValidationRepository validationRepository, IESPPVolatilityRateRepository esppVolatilityRateRepository, IESPPForfeitureExpPercentRepository esppForfeitureExpPercentRepository,
            IESPPEquityholderPayrollDataRepository esppEquityholderPayrollDataRepository, IESPPParticipantPortalConfigRepository esppParticipantPortalConfigRepository, IESPPEligibilityRepository esppEligibilityRepository,
            IESPPEnrollmentRepository esppEnrollmentRepository, IESPPEnrollmentPeriodRepository esppEnrollmentPeriodRepository, IESPPEmployeeTransactionRepository esppEmployeeTransactionRepository,
            IESPPPayrollElectionRepository esppPayrollElectionRepository, IESPPPurchasePeriodRepository esppPurchasePeriodRepository, IESPPPurchaseRepository esppPurchaseRepository, IEquityHolderRepository equityHolderRepository,
            IESPPTransactionsMoneyAmountRepository esppTransactionsMoneyAmountRepository, IESPPNotificationPreferenceRepository esppNotificationPreferenceRepository, ICommunicationRepository communicationRepository,
            IWorkflowRepository workflowRepository, IUserRepository userRepository, MaskingHelper maskingHelper)
        {
            _companyRepository = companyRepository;
            _esppRepository = esppRepository;
            _esppOfferingPeriodsRepository = esppOfferingPeriodsRepository;
            _esppPlansRepository = esppPlansRepository;
            _validationRepo = validationRepository;
            _dispositionsRepository = esppDispositionsRepository;
            _esppVolatilityRateRepository = esppVolatilityRateRepository;
            _esppForfeitureExpPercentRepository = esppForfeitureExpPercentRepository;
            _esppEquityholderPayrollDataRepository = esppEquityholderPayrollDataRepository;
            _esppParticipantPortalConfigRepository = esppParticipantPortalConfigRepository;
            _esppEligibilityRepository = esppEligibilityRepository;
            _esppEnrollmentRepository = esppEnrollmentRepository;
            _esppEnrollmentPeriodRepository = esppEnrollmentPeriodRepository;
            _esppEmployeeTransactionRepository = esppEmployeeTransactionRepository;
            _esppPayrollElectionRepository = esppPayrollElectionRepository;
            _esppPurchasePeriodRepository = esppPurchasePeriodRepository;
            _esppPurchaseRepository = esppPurchaseRepository;
            _equityHolderRepository = equityHolderRepository;
            _esppTransactionsMoneyAmountRepository = esppTransactionsMoneyAmountRepository;
            _esppNotificationPreferenceRepository = esppNotificationPreferenceRepository;
            _communicationRepository = communicationRepository;
            _workflowRepository = workflowRepository;
            _userRepository = userRepository;
            _maskingHelper = maskingHelper;
        }

        /// <summary>
        /// Looks for ESPP offering periods that haven't been activated and looks for ESPP plans that don't export contribution treatments defined
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [Route("validation")]
        [HttpGet]
        [SkipURLCheck]
        [ResponseType(typeof(MetaData<string>))]
        [Trace]
        public HttpResponseMessage ESPPValidationCheck()
        {
            StringBuilder alertBuilder = new StringBuilder();
            var offeringMsg = _esppRepository.OfferingPeriodNotActivatedMessage(SessionVars.CompanyID);
            var planTermMsg = _esppRepository.PlanTermContribUndefinedMessage(SessionVars.CompanyID);
            if (!string.IsNullOrEmpty(offeringMsg))
            {
                alertBuilder.Append("You have at least one Offering Period that has not been activated.<br /><br />");
                alertBuilder.Append(offeringMsg);
                alertBuilder.Append("Offering Periods must be activated before expense can be calculated.<br /><br />");
                alertBuilder.Append("In addition to preparing your data for expense calculations, the Offering Period Activation process is also required if your export ");
                alertBuilder.Append("allows for residual balance carry forward from one Offering to another or continued participation from one Offering to another.<br /><br />");
            }

            if (!string.IsNullOrEmpty(planTermMsg))
            {
                alertBuilder.Append("<br /><br />You have at least one export where Treatment of Contributions upon Termination is not set.<br /><br />");
                alertBuilder.Append(planTermMsg);
            }

            return Request.CreateResponseMessage(alertBuilder.ToString());
        }

        /// <summary>
        /// Gets espp plans for a company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("plans")]
        [ResponseType(typeof(MetaData<List<ESPPPlanDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppPlans()
        {
            var esppPlans = _esppRepository.GetEsppPlans(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ESPPPlanDTO>>(esppPlans);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets espp plans for a company by securityId.  Used from ESPP Plan Admin role.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("planslistbysecurity/{securityId:int}")]
        [ResponseType(typeof(MetaData<List<ESPPPlanDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppPlansListbySecurity(int securityId)
        {
            var esppPlans = _esppPlansRepository.GetEsppPlansbySecurity(SessionVars.CompanyID, securityId);
            var dtos = Mapper.Map<List<ESPPPlanDTO>>(esppPlans);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets espp plans for a company.  Used from ESPP Plan Admin role.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("planslist")]
        [ResponseType(typeof(MetaData<List<ESPPPlanDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppPlansList()
        {
            var esppPlans = _esppPlansRepository.GetEsppPlans(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ESPPPlanDTO>>(esppPlans);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Create a new ESPP Plan
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("planslist")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateEsppPlan(ESPPPlanDTO model)
        {
            ESPPPlan esppPlan;
            try
            {
                esppPlan = Mapper.Map<ESPPPlan>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPPPlan");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error creating the ESPP Plan.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = esppPlan.Save(SessionVars.CompanyID, SessionVars.UserID, _validationRepo, _esppPlansRepository);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Make updates to an existing ESPP plan
        /// </summary>
        /// <param name="planId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("planslist/detail/{planId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateESPPPlan(int planId, ESPPPlanDTO model)
        {
            ISaveResult result;

            try
            {
                var esppPlan = Mapper.Map<ESPPPlan>(model);
                esppPlan.Id = planId;
                result = esppPlan.Save(SessionVars.CompanyID, SessionVars.UserID, _validationRepo, _esppPlansRepository);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPPPlan");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error saving the ESPP plan");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Finds a plan with top-level information. Use other calls to get full details.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("planslist/detail/{planId:int}")]
        [ResponseType(typeof(ESPPPlanDTO))]
        [Trace]
        public HttpResponseMessage GetPlan(int planId)
        {
            var plan = _esppPlansRepository.GetEsppPlan(planId);
            var dto = Mapper.Map<ESPPPlanDTO>(plan);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Delete Espp Plan
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("planslist/detail/{planId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEsppPlan(int planId)
        {
            ISaveResult result;
            try
            {
                result = _esppPlansRepository.DeleteEsppPlan(planId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while deleting ESPP Plan");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while deleting ESPP Plan.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets espp Volatility Rate for a company.  Used from ESPP Plan Admin role.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("volatilityrate")]
        [ResponseType(typeof(MetaData<List<ESPPVolatilityRateDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppVolatilityRateList()
        {
            var esppvolatilityrates = _esppVolatilityRateRepository.GetEsppVolatilityRates(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ESPPVolatilityRateDTO>>(esppvolatilityrates);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Create a new ESPP VolatilityRate
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("volatilityrate")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateEsppVolatilityRate(ESPPVolatilityRateDTO model)
        {
            ESPPVolatilityRate esppVolatilityRate;
            try
            {
                esppVolatilityRate = Mapper.Map<ESPPVolatilityRate>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPP Volatility Rate");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error creating the ESPP Volatility Rate.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = esppVolatilityRate.Save(SessionVars.CompanyID, SessionVars.UserID, _validationRepo, _esppVolatilityRateRepository);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Make updates to an existing ESPP VolatilityRate
        /// </summary>
        /// <param name="volatilityRateId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("volatilityrate/{volatilityRateId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateEsppVolatilityRate(ESPPVolatilityRateDTO model, int volatilityRateId)
        {
            ISaveResult result;

            try
            {
                var esppVolatilityRate = Mapper.Map<ESPPVolatilityRate>(model);
                esppVolatilityRate.VolatilityRateId = volatilityRateId;
                result = esppVolatilityRate.Save(SessionVars.CompanyID, SessionVars.UserID, _validationRepo, _esppVolatilityRateRepository);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPP Volatility Rate");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error saving the ESPP Volatility Rate");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Delete Espp VolatilityRate
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("volatilityrate/{volatilityRateId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEsppVolatilityRate(int volatilityRateId)
        {
            ISaveResult result;
            try
            {
                result = _esppVolatilityRateRepository.DeleteEsppVolatilityRate(volatilityRateId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while deleting ESPP VolatilityRate");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while deleting ESPP VolatilityRate.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Finds a VolatilityRate with top-level information.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("volatilityrate/detail/{volatilityRateId:int}")]
        [ResponseType(typeof(ESPPVolatilityRateOptionsDTO))]
        [Trace]
        public HttpResponseMessage GetEsppVolatilityRate(int volatilityRateId)
        {
            var plan = _esppVolatilityRateRepository.GetEsppVolatilityRateDetail(SessionVars.CompanyID, volatilityRateId);
            var dto = Mapper.Map<ESPPVolatilityRateOptionsDTO>(plan);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Finds a ESPP Participant Portal config.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("participantportal")]
        [ResponseType(typeof(ESPPParticipantPortalConfigDTO))]
        [Trace]
        public HttpResponseMessage GetEsppParticipantPortal()
        {
            var esppParticipantPortal = _esppParticipantPortalConfigRepository.GetEsppParticipantPortalConfig(SessionVars.CompanyID);
            var dto = Mapper.Map<ESPPParticipantPortalConfigDTO>(esppParticipantPortal);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Make updates to an existing ESPP Participant Portal config.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("participantportal")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateParticipantPortal(ESPPParticipantPortalConfigDTO model)
        {
            ISaveResult result;

            try
            {
                var esppParticipantPortal = Mapper.Map<ESPPParticipantPortalConfig>(model);
                result = esppParticipantPortal.Save(SessionVars.CompanyID, SessionVars.UserID, _validationRepo, _esppParticipantPortalConfigRepository);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPP Participant Portal");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error saving the ESPP Participant Portal");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets espp Forfeiture Percentage for a company.  Used from ESPP Plan Admin role.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("forfeiturepercentage")]
        [ResponseType(typeof(MetaData<List<ESPPForfeitureExpPercentDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppForfeiturePercentageList()
        {
            var esppForfeiturePercentages = _esppForfeitureExpPercentRepository.GetEsppForfeitureExpPercents(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ESPPForfeitureExpPercentDTO>>(esppForfeiturePercentages);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Create a new ESPP Forfeiture Percentage
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("forfeiturepercentage")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateEsppForfeiturePercentage(ESPPForfeitureExpPercentDTO model)
        {
            ESPPForfeitureExpPercent esppForfeitureExpPercent;
            try
            {
                esppForfeitureExpPercent = Mapper.Map<ESPPForfeitureExpPercent>(model);
                esppForfeitureExpPercent.CompanyId = SessionVars.CompanyID;
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPP Forfeiture Percentage");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error creating the ESPP Forfeiture Percentage.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = esppForfeitureExpPercent.Save(SessionVars.CompanyID, SessionVars.UserID, _validationRepo, _esppForfeitureExpPercentRepository);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Make updates to an existing ESPP Forfeiture Percentage
        /// </summary>
        /// <param name="forfeitureExpPctId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("forfeiturepercentage/detail/{forfeitureExpPctId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateEsppForfeiturePercentage(ESPPForfeitureExpPercentDTO model, int forfeitureExpPctId)
        {
            ISaveResult result;

            try
            {
                var esppForfeitureExpPercent = Mapper.Map<ESPPForfeitureExpPercent>(model);
                esppForfeitureExpPercent.Id = forfeitureExpPctId;
                result = esppForfeitureExpPercent.Save(SessionVars.CompanyID, SessionVars.UserID, _validationRepo, _esppForfeitureExpPercentRepository);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPP Forfeiture Percentage");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error saving the ESPP Forfeiture Percentage");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Get dropdown options for accounting pages
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("forfeitureoptions")]
        [ResponseType(typeof(ESPPForfeitureOptionsDTO))]
        [Trace]
        public HttpResponseMessage GetForfeitureOptions()
        {
            var forfeitureOptions = _esppForfeitureExpPercentRepository.GetEsppForfeitureOptions(SessionVars.CompanyID);
            var dtos = Mapper.Map<ESPPForfeitureOptionsDTO>(forfeitureOptions);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Delete Espp Esppforfeiturepercentage
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("forfeiturepercentage/{forfeitureExpPctId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEsppforfeiturepercentage(int forfeitureExpPctId)
        {
            ISaveResult result;
            try
            {
                result = _esppForfeitureExpPercentRepository.DeleteEsppForfeitureExpPercent(forfeitureExpPctId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while deleting ESPP Forfeiture Percentage");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while deleting ESPP Forfeiture Percentage.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Finds a forfeiturepercentage with top-level information.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("forfeiturepercentage/detail/{forfeiturepercentageId:int}")]
        [ResponseType(typeof(ESPPForfeitureExpPercentDTO))]
        [Trace]
        public HttpResponseMessage GetEsppForfeiturePercentage(int forfeiturepercentageId)
        {
            var plan = _esppForfeitureExpPercentRepository.GetEsppForfeitureExpPercent(SessionVars.CompanyID, forfeiturepercentageId);
            var dto = Mapper.Map<ESPPForfeitureExpPercentDTO>(plan);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Gets just enough data about salaries to generate a listview.
        /// </summary>
        /// <param name="pageSize">salaries per page</param>
        /// <param name="page">Page number</param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns>array of equityholders</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("salaries")]
        [ResponseType(typeof(MetaData<List<ESPPEquityholderPayrollDataDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppPayrollDatas(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            //var salaries = _esppEquityholderPayrollDataRepository.GetEsppEquityholderPayrollDataList(SessionVars.CompanyID);
            //var dtos = Mapper.Map<List<ESPPEquityholderPayrollDataDTO>>(salaries);
            //return Request.CreateResponseMessage(dtos);

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ?? new Dictionary<string, List<string>>();
            var deserializedSort = JsonConvert.DeserializeObject<SortDTO>(sort) ?? new SortDTO { SortColumn = null, SortDescending = false };
            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;
            var tuple = _esppEquityholderPayrollDataRepository.GetPayrolldataWithSprocNew(SessionVars.CompanyID, SessionVars.UserID, pageSize, page, deserializedFilters, deserializedSort.SortColumn, deserializedSort.SortDescending);
            var count = tuple.Item1;
            var payrollDatas = tuple.Item2;
            var dtos = Mapper.Map<List<ESPPEquityholderPayrollDataDTO>>(payrollDatas);

            _maskingHelper.Mask<List<ESPPEquityholderPayrollDataDTO>>(dtos);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;

        }

        /// <summary>
        /// Gets espp Participants for ESPP Salaries
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("salariesparticipants")]
        [ResponseType(typeof(MetaData<List<EquityHolderDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppParticipants([FromUri] string searchTerm)
        {
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _esppEquityholderPayrollDataRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var equityholders = _esppEquityholderPayrollDataRepository.GetEquityholderList(SessionVars.CompanyID, searchTerm);

            var dtos = Mapper.Map<List<EquityHolderDTO>>(equityholders);

            _maskingHelper.Mask<List<EquityHolderDTO>>(dtos);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Delete Espp payroll data
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("salaries/{payrollDataId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEsppPayrollData(int payrollDataId)
        {
            ISaveResult result;
            try
            {
                result = _esppEquityholderPayrollDataRepository.DeleteEsppEquityholderPayrollData(payrollDataId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while deleting ESPP payroll data");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while deleting ESPP payroll data.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets existing ESPP PayrollData
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("salaries/detail/{payrollDataId:int}")]
        [ResponseType(typeof(ESPPEquityholderPayrollDataDTO))]
        [FieldLevelRestrictionFilter(typeof(IESPPEquityholderPayrollDataRepository), EquityHolderFilterLevel.Salary, "payrollDataId")]
        [Trace]
        public HttpResponseMessage GetEsppPayrollData(int payrollDataId)
        {
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            var ops = _esppEquityholderPayrollDataRepository.GetEsppEquityholderPayrollData(payrollDataId);
            var dtos = Mapper.Map<ESPPEquityholderPayrollDataDTO>(ops);
            _maskingHelper.Mask<ESPPEquityholderPayrollDataDTO>(dtos);
            _maskingHelper.Mask<EquityHolderDTO>(dtos.EquityHolder);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Make updates to an existing ESPP PayrollData
        /// </summary>
        /// <param name="model"></param>
        /// <param name="payrollDataId"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("salaries/detail/{payrollDataId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateEsppPayrollData(ESPPEquityholderPayrollDataDTO model, int payrollDataId)
        {
            ISaveResult result;

            try
            {
                var esppPayrollData = Mapper.Map<ESPPEquityholderPayrollData>(model);
                result = esppPayrollData.Save(SessionVars.CompanyID, SessionVars.UserID, _validationRepo, _esppEquityholderPayrollDataRepository, false);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPP PayrollData");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error saving the ESPP PayrollData");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Create a new ESPP PayrollData
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("salaries/detail")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateEspPayrollData(ESPPEquityholderPayrollDataDTO model)
        {
            ESPPEquityholderPayrollData esppPayrollData;
            try
            {
                esppPayrollData = Mapper.Map<ESPPEquityholderPayrollData>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPP Forfeiture Percentage");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error creating the ESPP Forfeiture Percentage.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = esppPayrollData.Save(SessionVars.CompanyID, SessionVars.UserID, _validationRepo, _esppEquityholderPayrollDataRepository, true);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets espp offering periods for a company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("offeringperiods")]
        [ResponseType(typeof(MetaData<List<ESPPOfferingPeriodDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppOfferingPeriods()
        {
            var ops = _esppOfferingPeriodsRepository.GetEsppOfferingPeriodsList(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ESPPOfferingPeriodDTO>>(ops);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets espp offering periods for a company and Plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("offeringperiodsbyplan/{planId:int}")]
        [ResponseType(typeof(MetaData<List<ESPPOfferingPeriodDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppOfferingPeriodsbyplan(int planId)
        {
            var ops = _esppOfferingPeriodsRepository.GetEsppOfferingPeriodsListbyPlanId(SessionVars.CompanyID, planId);
            var dtos = Mapper.Map<List<ESPPOfferingPeriodDTO>>(ops);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Gets espp offering periods for a company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("dispositions")]
        [ResponseType(typeof(MetaData<List<ESPPDispositionDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppDispositions(int pageSize, int page, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            _dispositionsRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ?? new Dictionary<string, List<string>>();
            var deserializedSort = JsonConvert.DeserializeObject<SortDTO>(sort) ?? new SortDTO { SortColumn = null, SortDescending = false };
            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;
            var dispositions = _dispositionsRepository.GetEsppDispositionsWithPaging(SessionVars.CompanyID, pageSize, page, deserializedFilters, deserializedSort.SortColumn, deserializedSort.SortDescending);
            var count = _dispositionsRepository.CountEsppDispositions(SessionVars.CompanyID, deserializedFilters);
            var dtos = Mapper.Map<List<ESPPDispositionDTO>>(dispositions);
            // Perform Masking
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            foreach (var equityHolder in dtos.Select(x=>x.EquityHolder))
            {
                _maskingHelper.Mask<EquityHolderDTO>(equityHolder);
                _maskingHelper.Mask<EquityHolderInfoDTO>(equityHolder.EquityHolderInfo);
                _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(equityHolder.EquityHolderCompanyInfo);
            }
            var response = Request.CreateResponseMessage(dtos, count);
            return response;

        }

        /// <summary>
        /// Get disposition details
        /// </summary>
        /// <param name="dispositionId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("dispositions/{dispositionId:int}")]
        [ResponseType(typeof(ESPPDispositionDTO))]
        [FieldLevelRestrictionFilter(typeof(IESPPDispositionsRepository), EquityHolderFilterLevel.Disposition, "dispositionId")]
        [Trace]
        public HttpResponseMessage GetDisposition(int dispositionId)
        {
            var disposition = _dispositionsRepository.GetEsppDisposition(SessionVars.CompanyID, dispositionId);
            var dto = Mapper.Map<ESPPDispositionDTO>(disposition);
            // Perform Masking
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<ESPPDispositionDTO>(dto);
            _maskingHelper.Mask<EquityHolderDTO>(dto.EquityHolder);
            _maskingHelper.Mask<AddressDTO>(dto.EquityHolder.BusinessAddress);
            _maskingHelper.Mask<EquityHolderInfoDTO>(dto.EquityHolder.EquityHolderInfo);
            _maskingHelper.Mask<EquityHolderCompanyInfoDTO>(dto.EquityHolder.EquityHolderCompanyInfo);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Create a new ESPP Disposition
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("dispositions")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateEsppDisposition(ESPPDispositionDTO model)
        {
            ESPPDisposition esppDisposition;
            try
            {
                esppDisposition = Mapper.Map<ESPPDisposition>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPPDisposition");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error creating the ESPP Disposition.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = esppDisposition.Save(SessionVars.UserID, _validationRepo, _dispositionsRepository);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Make updates to an existing ESPP Disposition
        /// </summary>
        /// <param name="dispositionId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("dispositions/{dispositionId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateEsppDisposition(int dispositionId, ESPPDispositionDTO model)
        {
            ISaveResult result;

            try
            {
                var esppDisposition = Mapper.Map<ESPPDisposition>(model);
                esppDisposition.Id = dispositionId;
                result = esppDisposition.Save(SessionVars.UserID, _validationRepo, _dispositionsRepository);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPPDisposition");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error saving the ESPP Disposition");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets espp purchase lots for an equityholder in a company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("dispositionLots")]
        [ResponseType(typeof(MetaData<List<ESPPDispositionPurchaseLotDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppPurchaseLots(int eqhId, DateTime dispositionDt, int dispositionId)
        {
            var lots = _dispositionsRepository.GetPurchaseLots(SessionVars.CompanyID, eqhId, dispositionDt, dispositionId);
            var dtos = Mapper.Map<List<ESPPDispositionPurchaseLotDTO>>(lots);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Delete Espp Disposition
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("dispositions/{dispositionId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEsppDisposition(int dispositionId)
        {
            ISaveResult result;
            try
            {
                result = _dispositionsRepository.DeleteEsppDisposition(dispositionId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while deleting ESPP Disposition");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while deleting ESPP Disposition.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets espp purchase periods for a company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("purchaseperiods")]
        [ResponseType(typeof(MetaData<List<ESPPPurchasePeriodDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppPurchasePeriods()
        {
            var pps = _esppRepository.GetPurchasePeriods(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<ESPPPurchasePeriodDTO>>(pps);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Submits a manual ESPP export. Returns an error, if any.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the export. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("manualexport")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage SubmitManualExport(ESPPManualExportDTO exp)
        {
            var result = _esppRepository.SubmitExport(exp.ConnectorId, SessionVars.CompanyID, exp.ConnectorFileId,
                exp.EsppPlanId, exp.OfferingPeriodId, exp.PurchasePeriodId, exp.MasterPurchaseId, exp.DestinationCode, exp.ExportSentItems, exp.IsDelta, false);

            if (result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Submits a manual ESPP export. Returns an error, if any.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the export. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("manualexportforce")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage SubmitManualExportForce(ESPPManualExportDTO exp)
        {
            var result = _esppRepository.SubmitExport(exp.ConnectorId, SessionVars.CompanyID, exp.ConnectorFileId,
                exp.EsppPlanId, exp.OfferingPeriodId, exp.PurchasePeriodId, exp.MasterPurchaseId, exp.DestinationCode, exp.ExportSentItems, exp.IsDelta, true);

            if (result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Get Offering Period details
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}")]
        [ResponseType(typeof(ESPPOfferingPeriodDTO))]
        [Trace]
        public HttpResponseMessage GetOfferingPeriod(int offeringPeriodId)
        {
            var offeringPeriod = _esppOfferingPeriodsRepository.GetEsppOfferingPeriod(SessionVars.CompanyID,
                offeringPeriodId);
            var dto = Mapper.Map<ESPPOfferingPeriodDTO>(offeringPeriod);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Get Offering Period details
        /// </summary>
        /// <param name="offeringPeriodNumber"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/bynumber")]
        [ResponseType(typeof(ESPPOfferingPeriodDTO))]
        [Trace]
        public HttpResponseMessage GetEsppOfferingPeriodByNumber(string offeringPeriodNumber)
        {
            var offeringPeriod = _esppOfferingPeriodsRepository.GetEsppOfferingPeriod(SessionVars.CompanyID, offeringPeriodNumber);
            var dto = Mapper.Map<ESPPOfferingPeriodDTO>(offeringPeriod);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// Create a new offering period
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods")]
        [ResponseType(typeof(SaveResult))]
        [Trace]
        public HttpResponseMessage CreateOfferingPeriod(ESPPOfferingPeriodDTO model)
        {
            ESPPOfferingPeriod offeringPeriod;
            try
            {
                offeringPeriod = Mapper.Map<ESPPOfferingPeriod>(model);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPPOfferingPeriod");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error creating the offering period.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = offeringPeriod.Save(SessionVars.CompanyID, _validationRepo, _esppOfferingPeriodsRepository);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Save an existing offering period
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("offeringperiods/{offeringPeriodId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateOfferingPeriod(int offeringPeriodId, ESPPOfferingPeriodDTO model)
        {
            ISaveResult result;
            try
            {
                var offeringPeriod = Mapper.Map<ESPPOfferingPeriod>(model);
                offeringPeriod.Id = offeringPeriodId;
                result = offeringPeriod.Save(SessionVars.CompanyID, _validationRepo, _esppOfferingPeriodsRepository);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an error while mapping to ESPPOfferingPeriod");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error saving the offering period");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Delete an offering period
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("offeringperiods/{offeringPeriodId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteOfferingPeriod(int offeringPeriodId)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeleteOfferingPeriod(SessionVars.CompanyID, offeringPeriodId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unexpected error while deleting offering period");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while deleting offering period.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Get list of enrollment periods for a specific offering period
        /// </summary>
        /// <param name="offeringPeriodId">Offering Period ID</param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollmentperiods")]
        [ResponseType(typeof(MetaData<List<ESPPEnrollmentPeriodsDTO>>))]
        [Trace]
        public HttpResponseMessage GetEnrollmentPeriodsByOfferingPeriod(int offeringPeriodId)
        {
            var enrollmentPeriods = _esppOfferingPeriodsRepository.GetEnrollmentPeriods(SessionVars.CompanyID,
                offeringPeriodId);
            var dtos = Mapper.Map<List<ESPPEnrollmentPeriodsDTO>>(enrollmentPeriods);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Create a new Enrollment Period
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollmentperiods")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateEnrollmentPeriod(int offeringPeriodId, ESPPEnrollmentPeriodsDTO model)
        {
            ESPPEnrollmentPeriod period;
            ISaveResult result;
            try
            {
                period = Mapper.Map<ESPPEnrollmentPeriod>(model);
                result = period.Save(_validationRepo, _esppOfferingPeriodsRepository, SessionVars.CompanyID,
                    offeringPeriodId, null);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map enrollment period from DTO");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while saving Enrollment Period.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Save an existing enrollment period
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="enrollmentPeriodId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollmentperiods/{enrollmentPeriodId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SaveEnrollmentPeriod(int offeringPeriodId, int enrollmentPeriodId,
            ESPPEnrollmentPeriodsDTO model)
        {
            ESPPEnrollmentPeriod period;
            ISaveResult result;
            try
            {
                period = Mapper.Map<ESPPEnrollmentPeriod>(model);
                result = period.Save(_validationRepo, _esppOfferingPeriodsRepository, SessionVars.CompanyID,
                    offeringPeriodId, enrollmentPeriodId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map enrollment period from DTO");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while saving Enrollment Period.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Delete enrollment period.
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="enrollmentPeriodId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollmentperiods/{enrollmentPeriodId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEnrollmentPeriod(int offeringPeriodId, int enrollmentPeriodId)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeleteEnrollmentPeriod(SessionVars.CompanyID, offeringPeriodId,
                    enrollmentPeriodId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting enrollment period");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting enrollment period");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Get list of purchase periods for a specific offering period.
        /// </summary>
        /// <param name="offeringPeriodId">Offering Period ID</param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods")]
        [ResponseType(typeof(MetaData<List<ESPPPurchasePeriodDTO>>))]
        [Trace]
        public HttpResponseMessage GetPurchasePeriodsByOfferingPeriod(int offeringPeriodId)
        {
            var purchasePeriods = _esppOfferingPeriodsRepository.GetPurchasePeriods(SessionVars.CompanyID,
                offeringPeriodId);
            var dtos = Mapper.Map<List<ESPPPurchasePeriodDTO>>(purchasePeriods);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get a purchase period for a specific offering period by purchase period Id.
        /// </summary>
        /// <param name="offeringPeriodId">Offering Period ID</param>
        /// <param name="purchasePeriodId">Purchase Period ID</param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}")]
        [ResponseType(typeof(ESPPPurchasePeriodDTO))]
        [Trace]
        public HttpResponseMessage GetPurchasePeriodsByOfferingPeriodByPurchasePeriodId(int offeringPeriodId, int purchasePeriodId)
        {
            var purchasePeriods = _esppOfferingPeriodsRepository.GetPurchasePeriod(SessionVars.CompanyID,
                offeringPeriodId, purchasePeriodId);
            var dtos = Mapper.Map<ESPPPurchasePeriodDTO>(purchasePeriods);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Save Purchase Period
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="purchasePeriodId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SavePurchasePeriod(int offeringPeriodId, int purchasePeriodId, ESPPPurchasePeriodDTO model)
        {
            ISaveResult result;
            try
            {
                var period = Mapper.Map<ESPPPurchasePeriod>(model);
                result = period.Save(_esppOfferingPeriodsRepository, SessionVars.CompanyID, offeringPeriodId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while saving purchase period");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while saving purchase period.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Get list of contributions in a purchase period.
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="purchasePeriodId"></param>
        /// <param name="pageNum"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchTerm"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/contributions/participantslist")]
        [ResponseType(typeof(MetaData<List<EquityHolderDTO>>))]
        [Trace]
        public HttpResponseMessage GetContributionsParticipantsList(int offeringPeriodId, int purchasePeriodId, string searchTerm, int pageNum, int pageSize)
        {
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            _esppOfferingPeriodsRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            if (pageNum < 1) pageNum = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;

            var participants = _esppOfferingPeriodsRepository.GetEquityholderListForContribution(SessionVars.CompanyID, offeringPeriodId,
                purchasePeriodId, searchTerm, pageNum, pageSize);
            var count = _esppOfferingPeriodsRepository.CountEquityholderListForContribution(SessionVars.CompanyID, offeringPeriodId,
                purchasePeriodId, searchTerm);
            var dtos = Mapper.Map<List<EquityHolderDTO>>(participants);

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<IList<EquityHolderDTO>>(dtos);

            return Request.CreateResponseMessage(dtos, count);

        }

        /// <summary>
        /// Get Enrollment currency for the Enrolled participant 
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="purchasePeriodId"></param>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/contributions/participantslist/{equityHolderId:int}")]
        public HttpResponseMessage GetEnrollmentCurrencyForEquityHolder(int offeringPeriodId, int purchasePeriodId, int equityHolderId)
        {
            string currency = _esppOfferingPeriodsRepository.GetEnrollmentCurrencyForEquityHolder(SessionVars.CompanyID, offeringPeriodId, purchasePeriodId, equityHolderId);
            var dto = Mapper.Map<PrimitiveDTO>(currency);
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }

        /// <summary>
        /// Get list of contributions in a purchase period.
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="purchasePeriodId"></param>
        /// <param name="pageNum"></param>
        /// <param name="pageSize"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/contributions")]
        [ResponseType(typeof(MetaData<List<ESPPContributionDTO>>))]
        [Trace]
        public HttpResponseMessage GetPurchasePeriodContributions(int offeringPeriodId, int purchasePeriodId, int pageNum, int pageSize, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();
            _esppOfferingPeriodsRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (pageNum < 1) pageNum = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;

            var contributions = _esppOfferingPeriodsRepository.GetPurchasePeriodContributions(SessionVars.CompanyID,
                purchasePeriodId, pageSize, pageNum, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = _esppOfferingPeriodsRepository.CountContributions(SessionVars.CompanyID, purchasePeriodId, deserializedFilters);
            var dtos = Mapper.Map<List<ESPPContributionDTO>>(contributions);

            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<IList<ESPPContributionDTO>>(dtos);

            return Request.CreateResponseMessage(dtos, count);
        }

        /// <summary>
        /// Create a new contribution
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="purchasePeriodId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/contributions")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateContribution(int offeringPeriodId, int purchasePeriodId, ESPPContributionDTO model)
        {
            var bo = Mapper.Map<ESPPContribution>(model);
            try
            {
                var result = bo.Save(_esppOfferingPeriodsRepository, _validationRepo, SessionVars.CompanyID,
                    SessionVars.UserID);
                if (result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error creating contribution");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating contribution.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Delete a contribution
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="purchasePeriodId"></param>
        /// <param name="contributionId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/contributions/{contributionId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteContribution(int offeringPeriodId, int purchasePeriodId, int contributionId)
        {

            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeletePurchasePeriodContribution(SessionVars.CompanyID, contributionId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting enrollment period");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting enrollment period");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Delete All contributions for a Purchase Period
        /// </summary>
        /// <param name="purchasePeriodId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("offeringperiods/purchaseperiods/{purchasePeriodId:int}/allcontributions")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage deleteAllContributions(int purchasePeriodId)
        {

            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeleteAllContributions(purchasePeriodId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting the contributions");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting the contributions");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Get list of espp eligibilities 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/esppeligibility")]
        [ResponseType(typeof(MetaData<List<ESPPEligibilityDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppEligibilities(int offeringPeriodId, int pageNum, int pageSize, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            var deserializedSort = JsonConvert.DeserializeObject<SortDTO>(sort) ?? new SortDTO { SortColumn = null, SortDescending = false };
            // validate paging inputs
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (pageNum < 1) pageNum = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;
            var eligibilities = _esppOfferingPeriodsRepository.GetOfferingPeriodEligibilitiesWithPaging(SessionVars.CompanyID, offeringPeriodId, pageSize, pageNum, deserializedFilters, deserializedSort.SortColumn, deserializedSort.SortDescending);
            var count = _esppOfferingPeriodsRepository.CountOfferingPeriodEligibilities(SessionVars.CompanyID, offeringPeriodId, deserializedFilters);
            var dtos = Mapper.Map<List<ESPPEligibilityDTO>>(eligibilities);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<IList<ESPPEligibilityDTO>>(dtos);
            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Get list of espp enrollmentparticipant 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollments/participantlist")]
        [ResponseType(typeof(MetaData<List<EquityHolderDTO>>))]
        [Trace]
        public HttpResponseMessage GetEnrollmentParticipantList(int offeringPeriodId, int enrollmentPeriodId, string searchTerm)
        {
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            
            var participants = _esppOfferingPeriodsRepository.GetEnrollmentParticipantList(SessionVars.CompanyID, SessionVars.UserID, offeringPeriodId, enrollmentPeriodId, searchTerm);
            var dtos = Mapper.Map<List<EquityHolderDTO>>(participants);
            _maskingHelper.Mask<List<EquityHolderDTO>>(dtos);

            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get list of espp enrollmentparticipant 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //37294 
        [Route("offeringperiods/{enrollmentPeriodId:int}/esppeligibility/participantlist")]
        //[Route("offeringperiods/esppeligibility/participantlist")]
        [ResponseType(typeof(MetaData<List<ESPPEligibilityDTO>>))]
        [Trace]
        //public HttpResponseMessage GetEligibilityParticipantList(string searchTerm)
        public HttpResponseMessage GetEligibilityParticipantList(string searchTerm, int enrollmentPeriodId)
        {
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            _esppOfferingPeriodsRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            //var participants = _esppOfferingPeriodsRepository.GetEligibilityParticipantList(SessionVars.CompanyID, searchTerm);
            var participants = _esppOfferingPeriodsRepository.GetEligibilityParticipantList(SessionVars.CompanyID, searchTerm, enrollmentPeriodId);
            var dtos = Mapper.Map<List<ESPPEligibilityDTO>>(participants);
            _maskingHelper.Mask<List<ESPPEligibilityDTO>>(dtos);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get espp eligibility    
        /// </summary>
        /// <param name="eligibilityId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/esppeligibility/{eligibilityId:int}")]
        [ResponseType(typeof(ESPPEligibilityDTO))]
        [Trace]
        public HttpResponseMessage GetEsppEligibility(int eligibilityId)
        {
            var eligibility = _esppOfferingPeriodsRepository.GetEligibilityDetails(SessionVars.CompanyID, eligibilityId);
            var dto = Mapper.Map<ESPPEligibilityDTO>(eligibility);
            return Request.CreateResponse(dto);
        }

        /// <summary>
        /// Get dropdown options for Eligibility Details
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("eligibilityoptions")]
        [ResponseType(typeof(ESPPEligibilityOptionsDTO))]
        [Trace]
        public HttpResponseMessage GetEligibilityOptions()
        {
            var forfeitureOptions = _esppOfferingPeriodsRepository.GetEsppEligibilityOptions(SessionVars.CompanyID);
            var dtos = Mapper.Map<ESPPEligibilityOptionsDTO>(forfeitureOptions);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Create espp eligibility
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/esppeligibility")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateEligibility(ESPPEligibilityDTO model)
        {
            ISaveResult result;
            try
            {
                var bo = Mapper.Map<ESPPEligibility>(model);
                bo.CompanyId = SessionVars.CompanyID;
                result = bo.Save(_esppOfferingPeriodsRepository, _validationRepo, SessionVars.CompanyID, SessionVars.UserID);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while creating an eligibility");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while creating an eligibility.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Update espp eligibility
        /// </summary>
        /// <param name="model"></param>
        /// <param name="eligibilityId"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("offeringperiods/esppeligibility/{eligibilityId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateEligibility(int eligibilityId, ESPPEligibilityDTO model)
        {
            ISaveResult result;
            try
            {
                var bo = Mapper.Map<ESPPEligibility>(model);
                result = bo.Save(_esppOfferingPeriodsRepository, _validationRepo, SessionVars.CompanyID, SessionVars.UserID);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while updating an eligibility");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while updating an eligibility.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Delete an eligiblity
        /// </summary>
        /// <param name="eligibilityId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("offeringPeriods/esppeligibility/{eligibilityId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEligibility(int eligibilityId)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeleteEligibilty(SessionVars.CompanyID, eligibilityId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting an eligibility");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting an eligibility.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        //[HttpDelete]
        //[Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/contributions/{contributionId:int}")]
        //[ResponseType(typeof(ISaveResult))]
        //public HttpResponseMessage DeleteContribution(int offeringPeriodId, int purchasePeriodId, int contributionId)
        //{

        //    ISaveResult result;
        //    try
        //    {
        //        result = _esppOfferingPeriodsRepository.DeletePurchasePeriodContribution(SessionVars.CompanyID, contributionId);
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error("There was an unexpected error while deleting enrollment period", ex);
        //        var errResult = new SaveResult();
        //        errResult.Errors.Add("There was an unexpected error while deleting enrollment period");
        //        return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
        //    }
        //    return CreateResponseFromResult(result);
        //}

        /// <summary>
        /// Get enrollment for a offering period 
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="pageNum">Page number for paging</param>
        /// <param name="pageSize">Number of records to return</param>
        /// <param name="filters">Filters object</param>
        /// <param name="sort">Sort object</param>
        /// <param name="enrollmentId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollments")]
        [ResponseType(typeof(MetaData<List<ESPPEnrollmentDTO>>))]
        [FieldLevelRestrictionFilter(typeof(IESPPOfferingPeriodsRepository), EquityHolderFilterLevel.Enrollments, "offeringPeriodId", "enrollmentId")]
        [Trace]
        public HttpResponseMessage GetOfferingPeriodEnrollments(int offeringPeriodId, int pageNum, int pageSize, [FromUri] string filters = "", [FromUri] string sort = null, int? enrollmentId = null)
        {
            _esppOfferingPeriodsRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();
            var enrollments = _esppOfferingPeriodsRepository.GetOfferingPeriodEnrollments(SessionVars.CompanyID, offeringPeriodId, enrollmentId);
            var dtos = Mapper.Map<List<ESPPEnrollmentDTO>>(enrollments);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            _maskingHelper.Mask<IList<ESPPEnrollmentDTO>>(dtos);
            _maskingHelper.Mask<IList<EquityHolderDTO>>(dtos.Select(x => x.Equityholder).ToList());
            _maskingHelper.Mask<IList<EquityHolderInfoDTO>>(dtos.Select(x => x.Equityholder?.EquityHolderInfo).ToList());
            _maskingHelper.Mask<IList<EquityHolderCompanyInfoDTO>>(dtos.Select(x => x.Equityholder?.EquityHolderCompanyInfo).ToList());
            _maskingHelper.Mask<IList<AddressDTO>>(dtos.Select(x => x.Equityholder?.ResidentialAddress).ToList());
            _maskingHelper.Mask<IList<AddressDTO>>(dtos.Select(x => x.Equityholder?.BusinessAddress).ToList());
            return Request.CreateResponseMessage(dtos);
        }


        /// <summary>
        /// Get enrollment for a offering period 
        /// </summary>
        /// <param name="enrollmentPeriodId"></param>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollments")]
        [ResponseType(typeof(MetaData<String>))]
        [Trace]
        public HttpResponseMessage checkForOverlappingOPs(int enrollmentPeriodId, int equityHolderId)
        {
            var noOverlappingOPs = _esppOfferingPeriodsRepository.CheckForOverlappingOPs(SessionVars.CompanyID, enrollmentPeriodId, equityHolderId);
            return Request.CreateResponseMessage(noOverlappingOPs);
        }


        /// <summary>
        /// Get enrollment history for a enrollment
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="enrollmentId"></param>
        /// <param name="pageNum">Page number for paging</param>
        /// <param name="pageSize">Number of records to return</param>
        /// <param name="filters">Filters object</param>
        /// <param name="sort">Sort object</param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollments/{enrollmentId:int}/history")]
        [ResponseType(typeof(MetaData<List<ESPPElectionDTO>>))]
        [Trace]
        public HttpResponseMessage GetOfferingPeriodEnrollmentHistory(int offeringPeriodId, int enrollmentId, int pageNum, int pageSize, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            var deserializedSort = JsonConvert.DeserializeObject<SortDTO>(sort) ?? new SortDTO { SortColumn = null, SortDescending = false };
            // validate paging inputs
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (pageNum < 1) pageNum = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;
            _esppOfferingPeriodsRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var history = _esppOfferingPeriodsRepository.GetOfferingPeriodEnrollmentHistory(SessionVars.CompanyID, offeringPeriodId, enrollmentId, pageSize, pageNum, deserializedFilters, deserializedSort.SortColumn, deserializedSort.SortDescending);
            var count = _esppOfferingPeriodsRepository.CountOfferingPeriodEnrollmentHistory(SessionVars.CompanyID, offeringPeriodId, enrollmentId, deserializedFilters);
            var dtos = Mapper.Map<List<ESPPElectionDTO>>(history);
            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }
        /// <summary>
        /// Get enrollment for a offering period 
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="pageNum">Page number for paging</param>
        /// <param name="pageSize">Number of records to return</param>
        /// <param name="filters">Filters object</param>
        /// <param name="sort">Sort object</param>
        /// <param name="enrollmentId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollmentslist")]
        [ResponseType(typeof(MetaData<List<TempEnrollmentsDTO>>))]
        [Trace]
        public HttpResponseMessage GetOfferingPeriodEnrollmentsList(int offeringPeriodId, int pageNum, int pageSize, [FromUri] string filters = "", [FromUri] string sort = null, int? enrollmentId = null)
        {
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();
            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (pageNum < 1) pageNum = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;
            var tuple = _esppOfferingPeriodsRepository.GetEnrollmentsWithSprocNew(SessionVars.CompanyID, SessionVars.UserID,offeringPeriodId, pageSize, pageNum, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);

            var count = tuple.Item1;
            var enrollments = tuple.Item2;
            var dtos = Mapper.Map<List<TempEnrollmentsDTO>>(enrollments);
            // Perform Masking
            _maskingHelper.Mask(dtos);
            return Request.CreateResponseMessage(dtos, count);
        }

        /// <summary>
        /// Create a new Enrollment
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollments")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateEnrollment(int offeringPeriodId, ESPPEnrollmentDTO model)
        {
            var bo = Mapper.Map<ESPPEnrollment>(model);
            try
            {
                var result = bo.CreateEnrollment(_validationRepo, _esppOfferingPeriodsRepository, SessionVars.CompanyID,
                    SessionVars.UserID, SessionVars.SessionID);
                if (result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error creating enrollment");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating enrollment.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }


        /// <summary>
        /// Add a new cycle enrollment and election.
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="equityholderId"></param>
        /// <param name="model"></param>
        /// <param name="isDateChanged"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/{offeringPeriodId:int}/equityholder/{equityholderId:int}/enrollments")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreateEnrollment(int offeringPeriodId, int equityholderId, ESPPEnrollmentDTO model, bool isDateChanged = true)
        {
            var equityholder = _equityHolderRepository.FindById(equityholderId, model.Equityholder.CompanyId, DateTime.Now);
            model.Equityholder = Mapper.Map<EquityHolderDTO>(equityholder);
            var boEnrollment = Mapper.Map<ESPPEnrollment>(model);
            ISaveResult result = null;
            try
            {
                result = boEnrollment.CreateEnrollment(_validationRepo, _esppOfferingPeriodsRepository, model.Equityholder.CompanyId, SessionVars.UserID, SessionVars.SessionID);
                if (result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error Adding new cycle enrollment and election");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error adding new cycle enrollment and election.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// Delete an eligiblity
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="enrollmentId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollments")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEnrollment(int offeringPeriodId, int enrollmentId)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeleteEnrollment(SessionVars.CompanyID, enrollmentId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting an enrollment");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting an enrollment.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Delete an enrollment
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollment/delete")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEnrollment(int offeringPeriodId, ESPPEnrollmentDTO model)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeleteEnrollment(SessionVars.CompanyID, model.Id);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting an enrollment");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting an enrollment.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Delete an eligiblity
        /// </summary>
        /// <param name="enrollmentIds"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/delete/enrollments")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEnrollmentBatch(int[] enrollmentIds)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeleteEnrollmentBatch(SessionVars.CompanyID, enrollmentIds, SessionVars);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting an enrollment");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting an enrollment.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }


        /// <summary>
        /// Save Enrollment residual handling
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("offeringperiods/{offeringPeriodId:int}/setGrantDateFMV")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage setGrantDateMVForEnrollments(int offeringPeriodId)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.setGrantDateMVForEnrollments(offeringPeriodId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while updating the grant date and grant date FMV for enrollments");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while updating the grant date and grant date FMV for enrollments.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }


        /// <summary>
        /// Update Enrollment residual handling to plan setting
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("offeringperiods/{offeringPeriodId:int}/updateResidualSettingToPlan")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage updateResidualSettingToPlan(int offeringPeriodId)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.updateResidualSettingToPlan(offeringPeriodId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while updating the residual setting for enrollments");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while updating the residual setting for enrollments.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }


        /// <summary>
        /// Save Enrollment residual handling
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollments")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SaveEnrollmentResidualHandling(int offeringPeriodId, ESPPEnrollmentDTO model)
        {
            ISaveResult result;
            try
            {
                model.Equityholder = null;
                var enrl = Mapper.Map<ESPPEnrollment>(model);
                result = _esppOfferingPeriodsRepository.SaveEnrollmentResidualHandling(offeringPeriodId, enrl);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while saving purchase period");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while saving purchase period.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }
        /// <summary>
        /// Add a mid cycle election for enrollments.
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="enrollmentId"></param>
        /// <param name="model"></param>
        /// <param name="type"></param>
        /// <param name="isDateChanged"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollments/{enrollmentId:int}/midcycleelection")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage AddMidcycleElection(int offeringPeriodId, int enrollmentId, ESPPElectionDTO model, string type = "", bool isDateChanged = true)
        {
            var bo = Mapper.Map<ESPPElection>(model);
            ISaveResult result = null;
            try
            {
                result = bo.AddMidCycleElection(SessionVars.CompanyID, offeringPeriodId, enrollmentId, SessionVars.UserID,
                    SessionVars.SessionID, _esppOfferingPeriodsRepository, _validationRepo, isDateChanged, type);
                if (result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error Adding Mid cycle election");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error adding mid cycle election.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return Request.CreateResponse(HttpStatusCode.BadRequest, result);
        }

        /// <summary>
        /// delete mid-cycle election by enrollmentId and date
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="enrollmentId"></param>
        /// <param name="electionDate"></param>
        /// <param name="electionType"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollments/{enrollmentId:int}/midcycleelection")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteElection(int offeringPeriodId, int enrollmentId, DateTime electionDate, char electionType)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeleteElection(enrollmentId, electionDate, electionType);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting an election");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting an election.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets the reserve shares associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("planslist/detail/{planId:int}/ReserveShares")]
        [ResponseType(typeof(MetaData<List<ESPPPlanReserveDTO>>))]
        [Trace]
        public HttpResponseMessage GetPlanReserveShares(int planId)
        {
            var reserveShares = _esppPlansRepository.GetEsppPlanReserves(planId);
            var dtos = Mapper.Map<List<ESPPPlanReserveDTO>>(reserveShares);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the reserve shares associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("planslist/detail/{planId:int}/FMV")]
        [ResponseType(typeof(MetaData<List<ESPPPlanFMVDefinitionDTO>>))]
        [Trace]
        public HttpResponseMessage GetPlanFMVDefinition(int planId)
        {
            var fmvDefinition = _esppPlansRepository.GetEsppPlansFmvDefiniton(planId);
            var dtos = Mapper.Map<List<ESPPPlanFMVDefinitionDTO>>(fmvDefinition);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get purchases for a purchase period
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="purchasePeriodId"></param>
        /// <param name="includetemptable"></param>
        /// <param name="pageNum">Page number for paging</param>
        /// <param name="pageSize">Number of records to return</param>
        /// <param name="filters">Filters object</param>
        /// <param name="sort">Sort object</param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/purchases")]
        [ResponseType(typeof(MetaData<List<ESPPPurchaseDTO>>))]
        [Trace]
        public HttpResponseMessage GetPurchasePeriodPurchases(int offeringPeriodId, int purchasePeriodId, int includetemptable, int pageNum, int pageSize, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (pageNum < 1) pageNum = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;
            var tuple = _esppOfferingPeriodsRepository.GetPurchasePeriodPurchasesWithSprocNew(SessionVars.CompanyID, SessionVars.UserID,purchasePeriodId, includetemptable, pageSize, pageNum, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = tuple.Item1;
            var purchase = tuple.Item2;
            var dtos = Mapper.Map<List<ESPPPurchaseDTO>>(purchase);

            
            _maskingHelper.Mask<IList<ESPPPurchaseDTO>>(dtos);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;

        }

        /// <summary>
        /// Get master purchases for a purchase period
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("purchaseperiods/masterpurchases")]
        [ResponseType(typeof(MetaData<List<ESPPPurchaseDTO>>))]
        [Trace]
        public HttpResponseMessage GetPurchasePeriodMasterPurchases()
        {
            var purchases = _esppOfferingPeriodsRepository.GetPurchasePeriodMasterPurchases(SessionVars.CompanyID);
            var count = purchases.Count;
            var dtos = Mapper.Map<List<ESPPPurchaseDTO>>(purchases);
            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Activate Offering Period
        /// </summary>
        /// <param name="inFromOpId"></param>
        /// <param name="inActivateOpId"></param>
        /// <param name="inRollFwdType"></param>
        /// <param name="inInclude"></param>
        /// <param name="inWithdraw"></param>
        /// <param name="equityholders"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/activate")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage ActivateOfferingPeriod(int inFromOpId, int inActivateOpId, string inRollFwdType, int inInclude, int inWithdraw, [FromBody] List<EquityHolderDTO> equityholders)
        {
            try
            {
                var eqhs = Mapper.Map<List<EM.BusinessLogic.Equityholders.EquityHolder>>(equityholders);
                var result = _esppOfferingPeriodsRepository.SaveActivateOfferingPeriod(inFromOpId, inActivateOpId, inRollFwdType, inInclude, inWithdraw, SessionVars.UserID, eqhs);
                if (result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error Activating Offering Period.");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error Activating Offering Period.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// get Offering Period for Activation
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/activate")]
        [ResponseType(typeof(MetaData<List<ESPPOfferingPeriodDTO>>))]
        [Trace]
        public HttpResponseMessage GetOfferingPeriodsListForActivation(int offeringPeriodId)
        {
            var op = _esppOfferingPeriodsRepository.GetOfferingPeriodsListForActivation(offeringPeriodId);
            var dtos = Mapper.Map<List<ESPPOfferingPeriodDTO>>(op);
            var response = Request.CreateResponseMessage(dtos);
            return response;

        }

        /// <summary>
        /// Activate Offering Period
        /// </summary>
        /// <param name="inFromOpId"></param>
        /// <param name="inActivateOpId"></param>
        /// <param name="inRollFwdType"></param>
        /// <param name="inInclude"></param>
        /// <param name="inWithdraw"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/activationresults")]
        [ResponseType(typeof(MetaData<List<ESPPActivationDTO>>))]
        [Trace]
        public HttpResponseMessage PreviewActivation(int inFromOpId, int inActivateOpId, string inRollFwdType, int inInclude, int inWithdraw)
        {
            var tuple = _esppOfferingPeriodsRepository.PreviewActivationResult(inFromOpId, inActivateOpId, inRollFwdType, inInclude, inWithdraw, SessionVars.UserID, 0, 0, null);
            var count = tuple.Item1;
            var act = tuple.Item2;
            var dtos = Mapper.Map<List<ESPPActivationResultDTO>>(act);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;

        }

        /// <summary>
        /// Activation Refund for Offering Period
        /// </summary>
        /// <param name="inFromOpId"></param>
        /// <param name="inActivateOpId"></param>
        /// <param name="inRollFwdType"></param>
        /// <param name="inInclude"></param>
        /// <param name="inWithdraw"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/activationrefundresult")]
        [ResponseType(typeof(MetaData<List<ESPPActivationRefundDTO>>))]
        [Trace]
        public HttpResponseMessage PreviewActivationRefund(int inFromOpId, int inActivateOpId, string inRollFwdType, int inInclude, int inWithdraw)
        {
            var tuple = _esppOfferingPeriodsRepository.PreviewActivationRefund(inFromOpId, inActivateOpId, inRollFwdType, inInclude, inWithdraw, SessionVars.UserID, 0, 0, null);
            var count = tuple.Item1;
            var act = tuple.Item2;
            var dtos = Mapper.Map<List<ESPPActivationRefundDTO>>(act);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;

        }

        /// <summary>
        /// delete Actication
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("offeringperiods/{offeringPeriodId:int}/activate")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UndoActivateOfferingPeriod(int offeringPeriodId)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.UndoActivateOfferingPeriod(SessionVars.CompanyID, offeringPeriodId);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while undo-Activation");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while undo-Activation.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Create and update a new purcahse
        /// </summary>
        /// <param name="planId"></param>
        /// <param name="offeringPeriodId"></param>
        /// <param name="purchasePeriodId"></param>
        /// <param name="purchaseDate"></param>
        /// <param name="purchasePrice"></param>
        /// <param name="isTrial"></param>
        /// <param name="eIds"></param>
        /// <param name="settlementDate"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/purchases")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage CreatePurchasePeriodPurchases(int planId, int offeringPeriodId, int purchasePeriodId, DateTime purchaseDate, decimal purchasePrice, int isTrial, DateTime? settlementDate, int[] eIds)
        {
            try
            {
                var result = _esppOfferingPeriodsRepository.SavePurchase(SessionVars.CompanyID, planId,
                    offeringPeriodId, purchasePeriodId, purchaseDate, purchasePrice, SessionVars.UserID, isTrial, settlementDate, eIds);
                if (result.Successful)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error creating enrollment");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error creating enrollment.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
        }

        /// <summary>
        /// Create and update a new purchase.
        /// </summary>
        /// <param name="planId"></param>
        /// <param name="offeringPeriodId"></param>
        /// <param name="purchasePeriodId"></param>
        /// <param name="purchaseDate"></param>
        /// <param name="purchasePrice"></param>
        /// <param name="isTrial"></param>
        /// <param name="settlementDate"></param>
        /// <param name="availableForSaleDate"></param>
        /// <param name="pageNum"></param>
        /// <param name="pageSize"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param> 
        /// <returns></returns>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/previewpurchases")]
        [ResponseType(typeof(MetaData<List<ESPPPurchaseDTO>>))]
        [Trace]
        public HttpResponseMessage PreviewPurchases(
            int planId, int offeringPeriodId, int purchasePeriodId, DateTime purchaseDate, decimal purchasePrice
            , int isTrial, DateTime? settlementDate, DateTime? availableForSaleDate
            , int pageSize, int pageNum, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (pageNum < 1) pageNum = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;
            var tuple = _esppOfferingPeriodsRepository.PreviewPurchase(SessionVars.CompanyID, planId, offeringPeriodId, purchasePeriodId, purchaseDate, purchasePrice, SessionVars.UserID, isTrial, settlementDate, availableForSaleDate, pageSize, pageNum, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = tuple.Item1;
            var purchase = tuple.Item2;
            var dtos = Mapper.Map<List<ESPPPurchaseDTO>>(purchase);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;

        }
        /// <summary>
        /// Get the shares available
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/purchases/validatesharesavailable")]
        [ResponseType(typeof(int))]
        [Trace]
        public HttpResponseMessage GetMarketPriceForESPP(int offeringPeriodId, int purchasePeriodId, int esppPlanId, DateTime purchaseDate)
        {
            var sharesAvailable = _esppOfferingPeriodsRepository.GetAvailableShares(esppPlanId, purchaseDate);
            var dto = new PrimitiveDTO() { Value = sharesAvailable };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }


        ///<summary>
        ///check if the residuals from purchase period has already been used in a purchase in the next purchase period.
        ///<returns>boolean</returns>
        ///</summary>
        [HttpGet]
        [Route("offeringperiods/purchaseperiods/{purchasePeriodId:int}/purchases/areResidualsUsedInNextPurchase")]
        [ResponseType(typeof(bool))]
        [Trace]
        public HttpResponseMessage AreResidualsUsedInNextPurchase(int purchasePeriodId)
        {
            var areResidualsUsed = _esppOfferingPeriodsRepository.AreResidualsUsedInNextPurchase(purchasePeriodId);
            var dto = new PrimitiveDTO() { Value = areResidualsUsed };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }

        /// <summary>
        /// Get the shares available
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/purchases/validateFiscalCalendarYear")]
        [ResponseType(typeof(DateTime))]
        [Trace]
        public HttpResponseMessage GetFiscalCalendarYear(int offeringPeriodId, DateTime purchaseDate)
        {
            var annualLimitStartDate = _esppOfferingPeriodsRepository.GetFiscalCalendarYear(offeringPeriodId, purchaseDate);
            var dto = new PrimitiveDTO() { Value = annualLimitStartDate };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }



        /// <summary>
        /// delete a purchase.  This API is not called from the purchases list page in Diablo.
        /// Instead "DeletePurchaseBatch" API will be called.  But leaving this API intact so it will still work when being called from other places.
        /// The difference between this API and "DeletePurchaseBatch" API is that, this one processes only 1 transaction in a call.  But "DeletePurchaseBatch"
        /// processes a list of transactions.
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <param name="purchasePeriodId"></param>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/purchases/{transactionId:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeletePurchase(int offeringPeriodId, int purchasePeriodId, int transactionId)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeletePurchase(purchasePeriodId, transactionId, SessionVars.UserID);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting a purchase");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting a purchase.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }


        /// <summary>
        /// Delete set of purchase transactions. This API is invoked when individual purchase transactions are selected for deleting in the purchases list page in Diablo.
        /// </summary>
        /// <param name="purchaseTransactionIds"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("offeringperiods/purchaseperiods/purchases/deletePurchaseTransactions")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeletePurchaseBatch(int[] purchaseTransactionIds)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeletePurchaseBatch(purchaseTransactionIds, SessionVars.UserID);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting a purchase");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting a purchase");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }


        /// <summary>
        /// delete entire purchase
        /// </summary>
        /// <param name="purchasePeriodId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("offeringperiods/purchaseperiods/{purchasePeriodId:int}/purchases/entirepurchase")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEntirePurchase(int purchasePeriodId)
        {
            ISaveResult result;
            try
            {
                result = _esppOfferingPeriodsRepository.DeleteEntirePurchase(SessionVars.CompanyID, purchasePeriodId, SessionVars.UserID);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while deleting entire purchase");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while deleting entire purchase.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets active Enrollment Period variable
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollmentperiods/activeenrollmentperiod")]
        [ResponseType(typeof(string))]
        [Trace]
        public HttpResponseMessage GetActiveEnrollmentPeriod(int offeringPeriodId)
        {
            int activeEnrollmentPeriod = _esppOfferingPeriodsRepository.GetActiveEnrollmentPeriod(offeringPeriodId);
            var dto = new PrimitiveDTO { Value = activeEnrollmentPeriod };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }

        /// <summary>
        /// Gets active Enrollment Period variable
        /// </summary>
        /// <param name="offeringPeriodId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/enrollmentperiods/activeenrollmentperiodId")]
        [ResponseType(typeof(string))]
        [Trace]
        public HttpResponseMessage GetActiveEnrollmentPeriodId(int offeringPeriodId)
        {
            int activeEnrollmentPeriodId = _esppOfferingPeriodsRepository.GetActiveEnrollmentPeriodId(offeringPeriodId);
            var dto = new PrimitiveDTO { Value = activeEnrollmentPeriodId };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }

        #region equity holder
        /// <summary>
        /// Get equity holder ESPP dispositions 
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityHolder/{equityHolderId:int}/dispositions")]
        [ResponseType(typeof(MetaData<List<ESPPDispositionDTO>>))]
        [Trace]
        public HttpResponseMessage EquityHolderDispositions(int equityHolderId)
        {
            var dispositions = _dispositionsRepository.GetEsppDispositionsByEquityHolderId(SessionVars.CompanyID, equityHolderId);
            var dtos = Mapper.Map<List<ESPPDispositionDTO>>(dispositions);
            var response = Request.CreateResponseMessage(dtos, dispositions.Count);
            return response;
        }

        /// <summary>
        /// Update equity holder ESPP dispositions 
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("equityHolder/{equityHolderId:int}/dispositionLot")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage UpdateEquityHolderDispositionLot(int equityHolderId, ESPPDispositionPurchaseLotDTO model)
        {
            var dispLot = Mapper.Map<ESPPDispositionPurchaseLot>(model);
            var result = _dispositionsRepository.UpdateDispositionPurchaseLot(SessionVars.UserID, dispLot);
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Get equity holder ESPP contributions 
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityHolder/{equityHolderId:int}/contributions")]
        [ResponseType(typeof(MetaData<List<ESPPContributionDTO>>))]
        [Trace]
        public HttpResponseMessage EquityHolderContributions(int equityHolderId)
        {
            var contributions = _esppEmployeeTransactionRepository.GetESPPContributionsByEquityHolderId(SessionVars.CompanyID, equityHolderId);
            var dtos = Mapper.Map<List<ESPPContributionDTO>>(contributions);
            var response = Request.CreateResponseMessage(dtos, contributions.Count);
            return response;
        }

        /// <summary>
        /// Get equity holder ESPP eligibilities by equity holder code
        /// </summary>
        /// <param name="equityHolderCode"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityHolder/eligibilities")]
        [ResponseType(typeof(MetaData<List<ESPPEligibilityShallowDTO>>))]
        [Trace]
        public HttpResponseMessage EquityHolderEligibilitiesByCode([FromUri] string equityHolderCode)
        {
            var eligibilities = _esppEligibilityRepository.GetESPPEligibilitiesByEquityHolderCode(SessionVars.CompanyID, equityHolderCode);
            var dtos = Mapper.Map<List<ESPPEligibilityShallowDTO>>(eligibilities);
            var response = Request.CreateResponseMessage(dtos, eligibilities.Count);
            return response;
        }

        /// <summary>
        /// Get equity holder ESPP enrollments 
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityHolder/{equityHolderId:int}/enrollments")]
        [ResponseType(typeof(MetaData<List<ESPPEnrollmentDTO>>))]
        [Trace]
        public HttpResponseMessage EquityHolderEnrollments(int equityHolderId)
        {
            var enrollments = _esppEnrollmentRepository.GetESPPEnrollmentsByEquityHolderId(SessionVars.CompanyID, equityHolderId);
            var dtos = Mapper.Map<List<ESPPEnrollmentDTO>>(enrollments);
            var response = Request.CreateResponseMessage(dtos, enrollments.Count);
            return response;
        }

        /// <summary>
        /// Get equity holder ESPP enrollment periods 
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityHolder/{equityHolderId:int}/enrollmentPeriods")]
        [ResponseType(typeof(MetaData<List<ESPPEnrollmentPeriodsDTO>>))]
        [Trace]
        public HttpResponseMessage EquityHolderEnrollmentPeriods(int equityHolderId)
        {
            var enrollmentPeriods = _esppEnrollmentPeriodRepository.GetESPPEnrollmentPeriodsByEquityHolderId(SessionVars.CompanyID, equityHolderId);
            var dtos = Mapper.Map<List<ESPPEnrollmentPeriodsDTO>>(enrollmentPeriods);
            var response = Request.CreateResponseMessage(dtos, enrollmentPeriods.Count);
            return response;
        }

        /// <summary>
        /// Get equity holder ESPP data by equity holder code
        /// </summary>
        /// <param name="equityHolderCode"></param>
        /// <param name="byId"></param>
        /// <param name="includeCompanyExtended"></param>
        /// <param name="includeDeletedPayrollElections"></param>
        /// <param name="includeDispositions"></param>
        /// <param name="includeEligibilities"></param>
        /// <param name="includeEmployeeEnrollments"></param>
        /// <param name="includeEmployeeTransactions"></param>
        /// <param name="includeEnrollmentPeriods"></param>
        /// <param name="includeEquityHolderData"></param>
        /// <param name="includeEquityHolderPayrollData"></param>
        /// <param name="includeOfferingPeriods"></param>
        /// <param name="includePayrollElections"></param>
        /// <param name="includePlans"></param>
        /// <param name="includePurchasePeriods"></param>
        /// <param name="includePurchases"></param>
        /// <param name="includeResetOfferingPeriods"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityHolder/esppData")]
        [ResponseType(typeof(MetaData<ESPPDataDTO>))]
        [Trace]
        public HttpResponseMessage EquityHolderEsppData([FromUri] string equityHolderCode, [FromUri] bool byId = false, [FromUri] bool includeCompanyExtended = false,
            [FromUri] bool includeDeletedPayrollElections = false, [FromUri] bool includeDispositions = false, [FromUri] bool includeEligibilities = false, [FromUri] bool includeEmployeeEnrollments = false,
            [FromUri] bool includeEmployeeTransactions = false, [FromUri] bool includeEnrollmentPeriods = false, [FromUri] bool includeEquityHolderData = false,
            [FromUri] bool includeEquityHolderPayrollData = false, [FromUri] bool includeOfferingPeriods = false, [FromUri] bool includePayrollElections = false,
            [FromUri] bool includePlans = false, [FromUri] bool includePurchasePeriods = false, [FromUri] bool includePurchases = false, [FromUri] bool includeResetOfferingPeriods = false)
        {
            var begin = DateTime.Now;
            var dto = Mapper.Map<ESPPDataDTO>(_esppRepository.GetEsppData(new ESPPDataParameters(SessionVars.CompanyID, equityHolderCode, _companyRepository, _equityHolderRepository,
                _dispositionsRepository, _esppEligibilityRepository, _esppEmployeeTransactionRepository, _esppEnrollmentRepository, _esppEnrollmentPeriodRepository,
                _esppEquityholderPayrollDataRepository, _esppOfferingPeriodsRepository, _esppPlansRepository, _esppPayrollElectionRepository, _esppPurchasePeriodRepository,
                _esppPurchaseRepository, byId, includeCompanyExtended, includeDeletedPayrollElections, includeDispositions, includeEligibilities, includeEmployeeEnrollments, includeEmployeeTransactions,
                includeEnrollmentPeriods, includeEquityHolderData, includeEquityHolderPayrollData, includeOfferingPeriods, includePayrollElections, includePlans,
                includePurchasePeriods, includePurchases, includeResetOfferingPeriods)));
            var response = Request.CreateResponseMessage(dto);
            log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds);
            return response;
        }

        /// <summary>
        /// Get equity holder ESPP offering periods 
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityHolder/{equityHolderId:int}/offeringPeriods")]
        [ResponseType(typeof(MetaData<List<ESPPOfferingPeriodDTO>>))]
        [Trace]
        public HttpResponseMessage EquityHolderOfferingPeriods(int equityHolderId)
        {
            var offeringPeriods = _esppOfferingPeriodsRepository.GetEsppOfferingPeriodsListByEquityHolderId(SessionVars.CompanyID, equityHolderId);
            var dtos = Mapper.Map<List<ESPPOfferingPeriodDTO>>(offeringPeriods);
            var response = Request.CreateResponseMessage(dtos, offeringPeriods.Count);
            return response;
        }

        /// <summary>
        /// Get equity holder ESPP payroll data 
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityHolder/{equityHolderId:int}/payrollData")]
        [ResponseType(typeof(MetaData<ESPPEquityholderPayrollDataDTO>))]
        [Trace]
        public HttpResponseMessage EquityholderPayrollData(int equityHolderId)
        {
            var payrollData = _esppEquityholderPayrollDataRepository.GetEsppEquityholderPayrollDataByEquityHolderId(SessionVars.CompanyID, equityHolderId);
            var dtos = Mapper.Map<ESPPEquityholderPayrollDataDTO>(payrollData);
            var response = Request.CreateResponseMessage(dtos, 1);
            return response;
        }

        /// <summary>
        /// Get equity holder ESPP plans 
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityHolder/{equityHolderId:int}/plans")]
        [ResponseType(typeof(MetaData<List<ESPPPlanDTO>>))]
        [Trace]
        public HttpResponseMessage EquityholderPlans(int equityHolderId)
        {
            var esppPlans = _esppPlansRepository.GetEsppPlansByEquityHolderId(SessionVars.CompanyID, equityHolderId);
            var dtos = Mapper.Map<List<ESPPPlanDTO>>(esppPlans);
            return Request.CreateResponseMessage(dtos);
        }

        /// <summary>
        /// Get equity holder ESPP purchases 
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("equityHolder/{equityHolderId:int}/purchases")]
        [ResponseType(typeof(MetaData<List<ESPPPurchaseDTO>>))]
        [Trace]
        public HttpResponseMessage EquityholderPurchases(int equityHolderId)
        {
            var purchases = _esppEmployeeTransactionRepository.GetESPPPurchasesByEquityHolderId(SessionVars.CompanyID, equityHolderId);
            var dtos = Mapper.Map<List<ESPPPurchaseDTO>>(purchases);
            var response = Request.CreateResponseMessage(dtos, purchases.Count);
            return response;
        }
        #endregion

        #region "TransactionMoneyAmounts"

        /// <summary>
        /// Get list of transactions / events for the company
        /// </summary>
        /// <param name="pageNum"></param>
        /// <param name="pageSize"></param>
        /// <param name="filters"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("transactionAmounts")]
        [ResponseType(typeof(MetaData<List<ESPPTransactionsMoneyAmountDTO>>))]
        [Trace]
        public HttpResponseMessage GetTransactionAmounts(int pageNum, int pageSize, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            _esppTransactionsMoneyAmountRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (pageNum < 1) pageNum = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;

            var events = _esppTransactionsMoneyAmountRepository.GetTransactionsAmounts(SessionVars.CompanyID,
                pageSize, pageNum, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = _esppTransactionsMoneyAmountRepository.CountTransactions(SessionVars.CompanyID, deserializedFilters);
            var dtos = Mapper.Map<List<ESPPTransactionsMoneyAmountDTO>>(events);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID.ToInt(), SessionVars.UserID.ToInt());
            _maskingHelper.Mask<IList<ESPPTransactionsMoneyAmountDTO>>(dtos);
            return Request.CreateResponseMessage(dtos, count);
        }
        #endregion

        /// <summary>
        /// Get Enrollments
        /// </summary>
        /// <param name="pageNum">Page number for paging</param>
        /// <param name="pageSize">Number of records to return</param>
        /// <param name="filters">Filters object</param>
        /// <param name="sort">Sort object</param>
        /// <returns></returns>
        [HttpGet]
        [Route("enrollments")]
        [ResponseType(typeof(MetaData<List<ESPPEnrollmentListDTO>>))]
        [Trace]
        public HttpResponseMessage GetEnrollmentLists(int pageNum, int pageSize, [FromUri] string filters = "", [FromUri] string sort = null)
        {
            _esppEnrollmentRepository.SetRestrictionPredicate(SessionVars.UserID, SessionVars.CompanyID);
            var sortDto = !string.IsNullOrWhiteSpace(sort) ? JsonConvert.DeserializeObject<SortDTO>(sort) : new SortDTO();

            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (pageNum < 1) pageNum = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;
            var tuple = _esppEnrollmentRepository.GetESPPEnrollmentList(SessionVars.CompanyID, pageSize, pageNum, deserializedFilters, sortDto.SortColumn, sortDto.SortDescending);
            var count = tuple.Item1;
            var enrollments = tuple.Item2;
            var dtos = Mapper.Map<List<ESPPEnrollmentListDTO>>(enrollments);
            _maskingHelper.FetchConfiguration(SessionVars.CompanyID, SessionVars.UserID);
            _maskingHelper.Mask<IList<ESPPEnrollmentListDTO>>(dtos);
            var response = Request.CreateResponseMessage(dtos, count);
            return response;

        }

        /// <summary>
        /// Get if we can proceed with purchase
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("offeringperiods/{offeringPeriodId:int}/purchaseperiods/{purchasePeriodId:int}/purchases/canproceedwithpurchase")]
        [ResponseType(typeof(int))]
        [Trace]
        public HttpResponseMessage GetCanProceedWithPurchase(int offeringPeriodId, int purchasePeriodId)
        {
            var canProceedWithPurchase = _esppOfferingPeriodsRepository.GetContinueWithPurchase(purchasePeriodId);
            var dto = new PrimitiveDTO() { Value = canProceedWithPurchase };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }

        /// <summary>
        /// Get participant compensationcurrencycode
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("offeringperiods/{equityHolderId:int}/getcompensationcurrency")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Trace]
        public HttpResponseMessage GetCompensationCurrency(int equityHolderId)
        {
            var currencyCode = _esppOfferingPeriodsRepository.GetCompensationCountryCurrency(equityHolderId, SessionVars.CompanyID);
            var dto = new PrimitiveDTO() { Value = currencyCode };
            var response = Request.CreateResponse(HttpStatusCode.OK, dto);
            return response;
        }
        #region ESPP Notifications

        /// <summary>
        /// Gets the ESPP Notification Profile / Preferences
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("notifications/profile")]
        [ResponseType(typeof(MetaData<ESPPNotificationPreferenceDTO>))]
        [Trace]
        public HttpResponseMessage GetEsppNotificationProfile()
        {
            var esppNotificationPreferences = _esppNotificationPreferenceRepository.GetESPPNotificationPreferences(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID);
            var dto = Mapper.Map<ESPPNotificationPreferenceDTO>(esppNotificationPreferences);

            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Saves the ESPP Notification Profile / Preferences
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPut]
        [Route("notifications/profile/save/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SaveEsppNotificationProfile(int id, ESPPNotificationPreferenceDTO model)
        {
            ISaveResult result;
            try
            {
                var esppNotifPref = Mapper.Map<ESPPNotificationPreference>(model);
                esppNotifPref.NotificationPreferenceId = id;
                result = esppNotifPref.Save(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, _validationRepo, _esppNotificationPreferenceRepository);
            }
            catch (Exception ex)
            {
                log.Error(ex, "There was an unexpected error while saving the espp notification profile");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an unexpected error while saving the profile.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }
            return CreateResponseFromResult(result);
        }

        /// <summary>
        /// Gets the list of ESPP Notofications
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("notifications/administration/list")]
        [ResponseType(typeof(MetaData<List<NotificationDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppNotifications()
        {
            var messages = _communicationRepository.GetESPPNotifications(SessionVars.CompanyID);
            var count = _communicationRepository.CountESPPNotifications(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<NotificationDTO>>(messages);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        /// <summary>
        /// Gets the ESPP Notofication Options
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("notifications/administration/notification/options")]
        [ResponseType(typeof(NotificationCenterOptionDTO))]
        [Trace]
        public HttpResponseMessage GetEsppNotificationOptions()
        {
            var options = _communicationRepository.GetESPPNotificationCenterOptions(SessionVars.CompanyID);
            var dto = Mapper.Map<NotificationCenterOptionDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Create a notification
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("notifications/administration/notification/save/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage SaveEsppNotificationMessage(int id, NotificationDTO dto)
        {
            Notification notification;

            try
            {
                notification = Mapper.Map<Notification>(dto);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error while mapping notification dto to domain");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping notification dto to domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = notification.Save(_communicationRepository, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }


        /// <summary>
        /// Delete a notification
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("notifications/administration/notification/delete/{id:int}")]
        [ResponseType(typeof(ISaveResult))]
        [Trace]
        public HttpResponseMessage DeleteEsppNotificationMessage(int id)
        {
            var result = _communicationRepository.DeleteNotification(SessionVars.CompanyID, id);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Gets the list of ESPP Notifications History
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("notifications/history/list")]
        [ResponseType(typeof(MetaData<List<NotificationDTO>>))]
        [Trace]
        public HttpResponseMessage GetEsppWorkflowNotificationHistory(int page, int pageSize, [FromUri] string filters = "", [FromUri] string sort = "")
        {
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                                      new Dictionary<string, List<string>>();

            var deserializedSort = JsonConvert.DeserializeObject<SortDTO>(sort) ??
                                   new SortDTO { SortColumn = "LASTMODDATETIME", SortDescending = true };

            // validate paging inputs
            var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
            if (page < 1) page = 1;
            if (pageSize > maxPageSize) pageSize = maxPageSize;

            var tuple = _workflowRepository.GetWorkflowEmailHistory(SessionVars.CompanyID, pageSize, page,
                deserializedFilters, deserializedSort.SortColumn, deserializedSort.SortDescending);

            var count = tuple.Item1;
            var workflowEmails = tuple.Item2;

            var dtos = Mapper.Map<List<WorkflowEmailDTO>>(workflowEmails);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }

        #endregion

        /// <summary>
        /// get espp purchases associated with EquityHolderId
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{equityholderId:int}/getequityholderespppurchases")]
        [ResponseType(typeof(List<EquityHolderESPPPurchaseDTO>))]
        [Trace]
        public HttpResponseMessage GetEquityHolderEsppPurchases(int equityHolderId)
        {
            //This is a endpoint used by the partner API which does not set the company ID in the session so we need to check if the user has access to the company
            var result = _userRepository.GetCompanyAccess(SessionVars.UserID, SessionVars.RoleID, equityHolderId, out _);
            if (result != CompanyAccessResult.Authorized) return Request.CreateResponse(result == CompanyAccessResult.NotFound ? HttpStatusCode.NotFound : HttpStatusCode.Forbidden);

            List<EquityHolderESPPPurchase> equityHolderEsppPurchases = _esppRepository.GetEquityHolderEsppPurchases(equityHolderId);
            var dtos = Mapper.Map<List<EquityHolderESPPPurchaseDTO>>(equityHolderEsppPurchases);
            HttpResponseMessage response = Request.CreateResponse(dtos);
            return response;
        }

    }
}

