using AutoMapper;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO;
using EM.DTO.Companies;
using EM.Services.Helpers;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// All things taxes
    /// </summary>
    [RoutePrefix("rule")]
    public class CompanyPlanRuleController : BaseController
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<TaxController>();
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

    }
}
