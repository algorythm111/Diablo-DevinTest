using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans;
using EM.DTO;
using EM.DTO.Awards;
using EM.DTO.Common;
using EM.DTO.Plans;
using EM.DTO.Taxes;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Attributes;
using EM.Services.Helpers;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("plan")]
    public class PlanController : BaseController
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<PlanController>();
        private readonly IPlanRepository _planRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPlanValidationRepository _planValidationRepository;

        private int UserId
        {
            get
            {
                return SessionVars.UserID;
            }
        }

        private int CompanyId
        {
            get
            {
                return SessionVars.ProxyCompanyID == 0
                    ? SessionVars.ProxyCompanyID
                    : SessionVars.CompanyID;
            }
        }

        private int EquityHolderId
        {
            get
            {
                return SessionVars.ProxyEquityHolderID == 0
                    ? SessionVars.ProxyEquityHolderID
                    : SessionVars.EquityHolderID;
            }
        }

        private int RoleId
        {
            get
            {
                return SessionVars.RoleID;
            }
        }

        private bool CapTablesAnalyticsEnabled
        {
            get
            {
                return _companyRepository.IsCapTableAnalyticsEnabled(CompanyId)
                    && _userRepository.IsCapTableAnalyticsEnabled(UserId);
            }
        }

        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public PlanController(
            IPlanRepository planRepository,
            ICompanyRepository companyRepository,
            IUserRepository userRepository,
            IPlanValidationRepository planValidationRepository
        )
        {
            _planRepository = planRepository;
            _companyRepository = companyRepository;
            _userRepository = userRepository;
            _planValidationRepository = planValidationRepository;
        }

        /// <summary>
        /// Looks for plans that don't have a FMV and looks for missing exercise payment rounding. LEGACY SUPPORT
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("validation")]
        [ResponseType(typeof(MetaData<string>))]
        [Transaction(Web = true)]
        public HttpResponseMessage PlanValidation()
        {
            StringBuilder alertBuilder = new StringBuilder();
            var isFMVProblem = _planRepository.PlansWithoutFMVRecords(SessionVars.CompanyID) > 0;
            var isEPRProblem = _planRepository.PlansWithoutexercisePaymentRounding(SessionVars.CompanyID) > 0;

            if (isFMVProblem)
            {
                alertBuilder.Append("Fair Market Value (FMV) definitions have not yet been setup for one or more stock incentive plans. ");
                alertBuilder.Append(" FMV definitions must be selected before transactions can be added or viewed (grants, exercises, vesting, etc.). ");
                alertBuilder.Append(" To set up a Fair Market Value Definition for each plan, go to Maintenance | Stock Incentive Plans.");
            }

            if (isEPRProblem)
            {
                alertBuilder.Append("Share Payment Rounding definitions have not yet been setup for one or more stock incentive plans. ");
                alertBuilder.Append(" Share Payment Rounding definitions must be selected before exercises can be entered. ");
                alertBuilder.Append(" To set up a Share Payment Rounding definition for each plan, go to Maintenance | Stock Incentive Plans.");
            }

            return Request.CreateResponseMessage(alertBuilder.ToString());
        }

        /// <summary>
        /// Finds plan list view with minimal detail 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(MetaData<List<StockIncentivePlanDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPlanList(bool includeProposed = false)
        {
            var plans = _planRepository.GetPlans(CompanyId, includeProposed);
            var dtos = Mapper.Map<List<StockIncentivePlanDTO>>(plans);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Get just the plan names
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("names")]
        [ResponseType(typeof(List<string>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPlanNamesList()
        {
            var names = _planRepository.GetPlanNames(SessionVars.CompanyID);
            var response = Request.CreateResponseMessage(names);
            return response;
        }

        /// <summary>
        /// Get the list of available exercise packages
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("exercisepackages")]
        [ResponseType(typeof(List<string>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetExercisePackagesList()
        {
            var packages = _planRepository.GetExercisePackages(SessionVars.CompanyID);
            var response = Request.CreateResponseMessage(packages);
            return response;
        }

        /// <summary>
        /// Finds a plan with top-level information. Use other calls to get full details.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}")]
        [ResponseType(typeof(StockIncentivePlanDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPlan(int planId, bool isProposed = false)
        {
            var plan = _planRepository.GetPlan(planId, SessionVars.CompanyID, isProposed);
            var dto = Mapper.Map<StockIncentivePlanDTO>(plan);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Get security currency for given plan id
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}/plansecuritycurrency")]
        [ResponseType(typeof(PrimitiveDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPlanSecurityCurrency(int planId)
        {
            var currency = _planRepository.GetPlanSecurityCurrency(planId, SessionVars.CompanyID);
            var dto = new PrimitiveDTO() { Value = currency };
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Gets the reserve share parameters associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}/ReserveShareParameters")]
        [ResponseType(typeof(MetaData<List<ReserveSharesParameterDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPlanReserveShareParameters(int planId, bool isProposed = false)
        {
            var rules = _planRepository.GetPlanReserveShareParameters(planId, SessionVars.CompanyID, isProposed);
            var dtos = Mapper.Map<List<ReserveSharesParameterDTO>>(rules);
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
        [Route("detail/{planId:int}/ReserveShares")]
        [ResponseType(typeof(MetaData<List<ReserveSharesDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPlanReserveShares(int planId, bool isProposed = false)
        {
            var reserveShares = _planRepository.GetPlanReserveShares(planId, SessionVars.CompanyID, isProposed);
            var dtos = Mapper.Map<List<ReserveSharesDTO>>(reserveShares);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the grant naming rules associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}/GrantNamingRules")]
        [ResponseType(typeof(MetaData<List<GrantNamingRuleDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPlanGrantNamingRules(int planId, bool isProposed = false)
        {
            var rules = _planRepository.GetPlanOptionGrantNamingRules(planId, SessionVars.CompanyID, isProposed);
            var dtos = Mapper.Map<List<GrantNamingRuleDTO>>(rules);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the provisions associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}/PlanProvisions")]
        [ResponseType(typeof(MetaData<List<PlanProvisionDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetPlanProvisions(int planId, bool isProposed = false)
        {
            var provisions = _planRepository.GetPlanProvisions(planId, SessionVars.CompanyID, isProposed);
            var dtos = Mapper.Map<List<PlanProvisionDTO>>(provisions);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the fair market value definitions associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}/FairMarketValueDefinitions")]
        [ResponseType(typeof(MetaData<List<FairMarketValueDefinitionDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetFairMarketValueDefinitions(int planId)
        {
            var fmvds = _planRepository.GetFairMarketValueDefinitions(planId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<FairMarketValueDefinitionDTO>>(fmvds);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the fair market value definitions associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}/RoundingRuleDefinitions")]
        [ResponseType(typeof(MetaData<List<RoundingRuleDefinitionDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetRoundingRuleDefinitions(int planId)
        {
            var rules = _planRepository.GetRoundingRuleDefinitions(SessionVars.CompanyID, planId);
            var dtos = Mapper.Map<List<RoundingRuleDefinitionDTO>>(rules);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the tax payment configurations associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}/TaxPaymentConfigurations")]
        [ResponseType(typeof(MetaData<List<TaxPaymentConfigurationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetTaxPaymentConfigurations(int planId, bool isProposed = false)
        {
            var taxPayments = _planRepository.GetPlanTaxPaymentConfigurations(planId, SessionVars.CompanyID, isProposed);
            var dtos = Mapper.Map<List<TaxPaymentConfigurationDTO>>(taxPayments);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the DEU configurations associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}/DividendEquivalentConfigurations")]
        [ResponseType(typeof(MetaData<List<DividendEquivalentConfigurationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetDividendEquivalentConfigurations(int planId)
        {
            var deuConfigs = _planRepository.GetPlanDividendEquivalentConfigurations(planId, SessionVars.CompanyID);
            var dtos = Mapper.Map<List<DividendEquivalentConfigurationDTO>>(deuConfigs);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the termination configurations associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}/TerminationConfigurations")]
        [ResponseType(typeof(MetaData<List<AwardTerminationConfigurationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetTerminationConfigurations(int planId, bool isProposed = false)
        {
            var termConfigs = _planRepository.GetPlanTerminationConfigurations(planId, SessionVars.CompanyID, isProposed);
            var dtos = Mapper.Map<List<AwardTerminationConfigurationDTO>>(termConfigs);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Gets the exercise payment / share election configurations associated with a plan
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("detail/{planId:int}/ExercisePaymentShareElections")]
        [ResponseType(typeof(MetaData<List<ExercisePaymentShareElectionConfigurationDTO>>))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetExercisePaymentShareElections(int planId, bool isProposed = false)
        {
            var configs = _planRepository.GetPlanExercisePaymentShareElectionConfigurations(planId, SessionVars.CompanyID, isProposed);
            var dtos = Mapper.Map<List<ExercisePaymentShareElectionConfigurationDTO>>(configs);
            var response = Request.CreateResponseMessage(dtos);
            return response;
        }

        /// <summary>
        /// Creates a new stock incentive plan. Returns an array of errors, if any.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the new plan. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(SavePlanResult))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage CreatePlan(StockIncentivePlanDTO planDTO)
        {
            if (SessionVars.SecurityLevel == 1 && (SessionVars.RoleID != (int)RoleEnum.Stock_Option_Admin || !planDTO.IsProposed))
            {
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Not authorized");
            }

            if (planDTO.IsProposed && !CapTablesAnalyticsEnabled)
            {
                var exResult = new SavePlanResult();
                exResult.AddError("Cannot update Plan - Cap Tables Analytics Feature is Not Enabled");
                var exResponse = Request.CreateResponse(HttpStatusCode.BadRequest, exResult);
                return exResponse;
            }
            StockIncentivePlan plan;
            try
            {
                plan = Mapper.Map<StockIncentivePlan>(planDTO);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Unable to map supplied plan with name of {PlanName} for company {CompanyId}", planDTO.PlanName, SessionVars.CompanyID);
                var errResult = new SavePlanResult();
                errResult.AddError("Missing required fields.");
                var errResponse = Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
                return errResponse;
            }

            plan.CompanyId = SessionVars.CompanyID;
            var validationResult = plan.Validate(_planValidationRepository);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(error => error.ErrorMessage).ToList();
                return CreateErrResponse(errors);
            }

            var result = _planRepository.CreatePlan(plan, plan.CompanyId, SessionVars.UserID);
            if (!result.Successful)
            {
                var errors = result.Errors.ToList();
                return CreateErrResponse(errors);
            }

            var response = Request.CreateResponse(HttpStatusCode.OK, result);
            return response;
        }

        /// <summary>
        /// Updates an existing plan. The entire plan must be sent as the deltas will be updated. Be sure to include ALL elements of the plan to include sub-collections.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors updating the plan. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("detail/{planId:int}")]
        [ResponseType(typeof(SavePlanResult))]
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage UpdatePlan(int planId, StockIncentivePlanDTO planDTO)
        {
            if (SessionVars.SecurityLevel == 1 && SessionVars.RoleID != (int)RoleEnum.Stock_Option_Admin)
            {
                return Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Not authorized");
            }
            if (planDTO.IsProposed && !CapTablesAnalyticsEnabled)
            {
                var exResult = new SavePlanResult();
                exResult.AddError("Cannot update plan - Cap Tables Analytics Feature is Not Enabled");
                var exResponse = Request.CreateResponse(HttpStatusCode.BadRequest, exResult);
                return exResponse;
            }
            if (planId != planDTO.Id)
            {
                var errors = new List<string> { "Plan ID mismatch" };
                CreateErrResponse(errors);
            }

            var plan = Mapper.Map<StockIncentivePlan>(planDTO);
            plan.CompanyId = SessionVars.CompanyID;
            var validationResult = plan.Validate(_planValidationRepository);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(error => error.ErrorMessage).ToList();
                return CreateErrResponse(errors);
            }

            var result = (SessionVars.SecurityLevel == 1 && SessionVars.RoleID == (int)RoleEnum.Stock_Option_Admin && !planDTO.IsProposed) ?
                _planRepository.UpdatePlanRights(plan, plan.CompanyId, SessionVars.UserID) :
                _planRepository.UpdatePlan(plan, plan.CompanyId, SessionVars.UserID);
            if (!result.Successful)
            {
                var errors = result.Errors.ToList();
                return CreateErrResponse(errors);
            }

            var response = Request.CreateResponse(HttpStatusCode.OK, result);
            return response;
        }

        /// <summary>
        /// Deletes an existing plan. This will irreversibly destroy all linked data.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors deleting the plan. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpDelete]
        [Route("detail/{planId:int}")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage DeletePlan(int planId, bool isProposed = false)
        {
            var plan = _planRepository.GetPlan(planId, SessionVars.CompanyID, isProposed);
            ISaveResult result = new SaveResult();
            try
            {
                if (plan.LinkedAwardTypes.Any())
                {
                    throw new InvalidOperationException("Cannot delete a plan with assigned grants/awards");
                }
                result = _planRepository.DeletePlan(planId, SessionVars.CompanyID, SessionVars.UserID, isProposed);
            }
            catch (Exception ex)
            {
                result.Errors.Add(ex.Message);
            }
            if (!result.Successful)
            {
                var errors = result.Errors.ToList();
                return CreateErrResponse(errors);
            }

            var response = Request.CreateResponse(HttpStatusCode.OK, result);
            return response;
        }

        /// <summary>
        /// Converts an existing proposed plan to regular plan.
        /// </summary>
        /// <param name="proposedPlanId"></param>
        /// <param name="planWithRoundingRulesDTO">Plan with rounding rules</param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors updating the plan. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("{proposedPlanId:int}/convertProposed")]
        [ResponseType(typeof(ISaveResult[]))]
        [Transaction(Web = true)]
        public HttpResponseMessage ConvertProposed(int proposedPlanId, StockIncentivePlanDTO planWithRoundingRulesDTO)
        {
            if (!CapTablesAnalyticsEnabled)
            {
                return Request.CreateResponse(HttpStatusCode.Forbidden);
            }

            var planWithRoundingRules = Mapper.Map<StockIncentivePlan>(planWithRoundingRulesDTO);
            var result = _planRepository.ConvertProposed(planWithRoundingRules, CompanyId, UserId);

            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [Trace]
        private HttpResponseMessage CreateErrResponse(IList<string> errors)
        {
            var errResult = new SavePlanResult();
            foreach (var error in errors)
            {
                errResult.AddError(error);
            }
            var errResponse = Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            return errResponse;
        }

    }
}
