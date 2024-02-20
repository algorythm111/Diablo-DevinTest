using EM.BusinessLogic.Interfaces.Services;
using System.Web.Http;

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

    }
}
