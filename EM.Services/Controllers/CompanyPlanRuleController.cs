using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO;
using EM.DTO.Companies;
using EM.Entities.Results;
using EM.Services.Helpers;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// All things taxes
    /// </summary>
    [RoutePrefix("CompanyPlanRule")]
    public class CompanyPlanRuleController : BaseController
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<CompanyPlanRuleController>();
        private readonly ICompanyPlanRuleService _companyPlanRuleService;
        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepo;

        /// <summary>
        /// Default ctor with DI 
        /// </summary>
        /// <param name="companyPlanRuleService"></param>
        /// <param name="companyPlanRuleRepository"></param>
        public CompanyPlanRuleController(ICompanyPlanRuleService companyPlanRuleService, ICompanyPlanRuleRepository companyPlanRuleRepository)
        {
            _companyPlanRuleService = companyPlanRuleService;
            _companyPlanRuleRepo = companyPlanRuleRepository;

        }

        #region Company Rule

        /// <summary>
        /// Gets a list of tax items for the currently logged in company
        /// </summary>
        /// <returns>tax items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [ResponseType(typeof(MetaData<List<CompanyRuleDTO>>))]
        [Route("rules")]
        [Transaction(Web = true)]
        public HttpResponseMessage GetRules()
        {
            var rules = _companyPlanRuleService.GetRules(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<CompanyRuleDTO>>(rules);

            var response = Request.CreateResponseMessage(dtos);
            return response;
        }
        #endregion

        #region Plan Rule
        #endregion

        /// <summary>
        /// Delete Company level plan's rule.
        /// </summary>
        /// <param name="ruleIds"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors occurred while deleting company level plan's rule(s). See validation error results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        /// <response code="500">Unhandled exception occurred.</response>
        [HttpDelete]
        [ResponseType(typeof(ISaveResult))]
        public async Task<HttpResponseMessage> DeleteCompanyLevelPlanRuleAsync([FromUri] Guid[] ruleIds)
        {
            ISaveResult result;
            try
            {
                result = await _companyPlanRuleRepo.DeleteCompanyLevelPlanRuleAsync(SessionVars.CompanyID, ruleIds);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unexpected error while deleting company level plan's rule(s).");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unexpected error while deleting company level plan's rule(s).");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return CreateResponseFromResult(result);
        }
    }
}
