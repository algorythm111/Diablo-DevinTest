using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO;
using EM.DTO.Awards;
using EM.DTO.Companies;
using EM.DTO.Plans;
using EM.Services.Attributes;
using EM.Services.Helpers;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using EM.BusinessLogic.Features.Enums;
using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Validation;
using FluentValidation;

namespace EM.Services.Controllers
{
    /// <summary>
    /// All Rules related to retirement eligibility
    /// </summary>
    [RoutePrefix("RetirementEligibility")]
    public class CompanyPlanRuleController : BaseController
    {
        private const string InValidRule = "Invalid Rule.";

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<CompanyPlanRuleController>();
        private readonly ICompanyPlanRuleService _companyPlanRuleService;

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="companyPlanRuleService"></param>
        public CompanyPlanRuleController(ICompanyPlanRuleService companyPlanRuleService)
        {
            _companyPlanRuleService = companyPlanRuleService;
        }

        #region Company Rule

        /// <summary>
        /// Gets a list of Rules for the currently logged in company
        /// </summary>
        /// <returns>Company Rule Mapping</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<CompanyRuleDTO>>))]
        [Route("rules/detail")]
        [Trace]
        [FeatureFlagEnabledFilter(FeatureCode.EnableRetirementEligibilityRule)]
        public HttpResponseMessage Detail([FromUri] string ruleUID)
        {
            var id = long.Parse(ruleUID);
            var rule = _companyPlanRuleService.GetRule(id);
            var response = Request.CreateResponseMessage(rule);
            return response;
        }


        /// <summary>
        /// Create Company Rule
        /// </summary>
        /// <returns>Rule</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [ResponseType(typeof(MetaData<List<CompanyRuleDTO>>))]
        [Route("rules/create")]
        [Trace]
        [FeatureFlagEnabledFilter(FeatureCode.EnableRetirementEligibilityRule)]
        public HttpResponseMessage CreateRule(CompanyRuleDTO CompanyRuleDTO)
        {
            CompanyRuleDTO.CompanyId = SessionVars.CompanyID;
            var result = _companyPlanRuleService.CreateRule(CompanyRuleDTO, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update Company Rule
        /// </summary>
        /// <returns>Rule</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [ResponseType(typeof(MetaData<List<CompanyRuleDTO>>))]
        [Route("rules/update")]
        [Trace]
        [FeatureFlagEnabledFilter(FeatureCode.EnableRetirementEligibilityRule)]
        public async Task<HttpResponseMessage> UpdateRule(CompanyRuleDTO CompanyRuleDTO)
        {
            CompanyRuleDTO.CompanyId = SessionVars.CompanyID;
            var result = await _companyPlanRuleService.UpdateRule(CompanyRuleDTO, SessionVars.UserID);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }


        /// <summary>
        /// Recalculate Company Rule
        /// </summary>
        /// <returns>result</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [ResponseType(typeof(MetaData<List<CompanyRuleDTO>>))]
        [Route("rules/update")]
        [Trace]
        [FeatureFlagEnabledFilter(FeatureCode.EnableRetirementEligibilityRule)]
        public async Task<HttpResponseMessage> RecalculateCompanyRules(long[] ruleUids)
        {
            var result = await _companyPlanRuleService.RecalculateCompanyRules(SessionVars.CompanyID, SessionVars.UserID, ruleUids);
            if (!result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }


        /// <summary>
        /// Recalculate RE DATE 
        /// </summary>
        /// <returns>result</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [ResponseType(typeof(DateTime))]
        [Route("rules/getCalculatedGrantREDate")] //GetCalculatedGrantREDate
        [Trace]
        public async Task<HttpResponseMessage> GetCalculatedGrantREDate(GrantRetirementEligibilityDto grantReDto)
        {
            var result = _companyPlanRuleService.GetCalculatedGrantREDate(grantReDto.PlanId, grantReDto.GrantIds.FirstOrDefault(), grantReDto.IsAward, grantReDto.IsTaxRe);
            if (result == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Gets a list of Rules for the currently logged in company
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<CompanyRuleDTO>>))]
        [Route("rules/GetGrantTypes")]
        [Trace]
        [FeatureFlagEnabledFilter(FeatureCode.EnableRetirementEligibilityRule)]
        public HttpResponseMessage GetGrantTypes()
        {
            var rules = _companyPlanRuleService.GetGrantTypes();
            var response = Request.CreateResponseMessage(rules);
            return response;
        }

        #endregion

        #region Plan Rule
        /// <summary>
        /// Gets a list of Rules for the currently logged in company
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<CompanyRuleDTO>>))]
        [Route("rules")]
        [Trace]
        [FeatureFlagEnabledFilter(FeatureCode.EnableRetirementEligibilityRule)]
        public HttpResponseMessage GetRules()
        {
            var rules = _companyPlanRuleService.GetRules(SessionVars.CompanyID);
            var response = Request.CreateResponseMessage(rules);
            return response;
        }

        /// <summary>
        /// Gets a list of Rules for the currently logged in company
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<PlanSettingDTO>))]
        [Route("rules/Plan/GetPlanRules")]
        [Trace]
        [FeatureFlagEnabledFilter(FeatureCode.EnableRetirementEligibilityRule)]
        public HttpResponseMessage GetPlanRules(int planId)
        {
            var rules = _companyPlanRuleService.GetPlanRules(planId);
            var response = Request.CreateResponseMessage(rules);
            return response;
        }

        /// <summary>
        /// Create/Update Plan Rule
        /// </summary>
        /// <returns>Rule</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [ResponseType(typeof(MetaData<List<PlanRuleDTO>>))]
        [Route("rules/Plan/AddRule")]
        [Trace]
        [FeatureFlagEnabledFilter(FeatureCode.EnableRetirementEligibilityRule)]
        public async Task<HttpResponseMessage> SavePlanRule(PlanRuleAndSettingDTO savePlanRuleDTO)
        {
            var result = savePlanRuleDTO.SavePlanRuleDTO.IsToRecalculate ? await _companyPlanRuleService.SavePlanRuleAndRecalculate(savePlanRuleDTO, SessionVars.CompanyID, SessionVars.UserID) :
            await _companyPlanRuleService.SavePlanRule(savePlanRuleDTO, SessionVars.CompanyID, SessionVars.UserID);
            ISaveResult shareSettingResult = null;
            if (savePlanRuleDTO.PlanRetirementEligibilitySettingDTO != null)
            {
                savePlanRuleDTO.PlanRetirementEligibilitySettingDTO.PlanId = savePlanRuleDTO.SavePlanRuleDTO.StockOptionPlanId;
                var newShareSetting = Mapper.Map<PlanRetirementEligibilitySetting>(savePlanRuleDTO.PlanRetirementEligibilitySettingDTO);
                await new PlanRetirementEligibilitySettingValidator().ValidateAndThrowAsync(newShareSetting);
                shareSettingResult = await _companyPlanRuleService.SaveShareSettings(newShareSetting, SessionVars.CompanyID, SessionVars.UserID);
            }
            if (result != null && !result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }

            if (shareSettingResult != null && !shareSettingResult.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, shareSettingResult);
            }

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }


        #endregion

        /// <summary>
        /// Delete Company level plan's rule.
        /// </summary>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors occurred while deleting company level plan's rule. See validation error results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpDelete]
        [Route("rules")]
        [ResponseType(typeof(ISaveResult))]
        [FeatureFlagEnabledFilter(FeatureCode.EnableRetirementEligibilityRule)]
        public async Task<HttpResponseMessage> DeleteCompanyLevelPlanRuleAsync([FromUri] string ruleId)
        {
            ISaveResult result;
            var errResult = new ResultErrorFactory();
            if (!long.TryParse(ruleId, out var id))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult.GetErrorResult(new[] { InValidRule }));
            }
            result = await _companyPlanRuleService.DeleteCompanyLevelPlanRuleAsync(SessionVars.CompanyID, SessionVars.UserID, id);

            if (result != null && !result.Successful)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
            return CreateResponseFromResult(result);
        }

        #region Grants

        /// <summary>
        /// Set Grant Retirement Eligibility using Plan RE Criteria
        /// </summary>
        /// <returns>Rule</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [ResponseType(typeof(ISaveResult))]
        [Route("rules/setGrantRetirementEligibility")]
        [Trace]
        public async Task<HttpResponseMessage> SetGrantRetirementEligibilityAsync(GrantRetirementEligibilityDto grantRetirementEligibility)
        {
            var result = await _companyPlanRuleService.SetGrantRetirementEligibilityAsync(grantRetirementEligibility.GrantIds, grantRetirementEligibility.PlanId, grantRetirementEligibility.IsAward, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }
        #endregion
    }
}
