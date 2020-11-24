using EM.BusinessLogic.Features;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Feature Flag endpoints
    /// </summary>
    [RoutePrefix("featureflags")]
    public class FeatureFlagController : BaseController
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IFeatureRepository _featureRepository;

        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public FeatureFlagController(IFeatureRepository featureRepository)
        {
            _featureRepository = featureRepository;
        }

        /// <summary>
        /// Check if feature is enabled for a company
        /// </summary>
        [HttpGet]
        [ResponseType(typeof(object))]
        [Route("isfeatureenabled")]
        [Transaction(Web = true)]
        public HttpResponseMessage IsFeatureEnabledForCompany(string featureCode)
        {
            IsFeatureEnabledResult result = _featureRepository.IsFeatureEnabled(featureCode, SessionVars.CompanyID);

            //DEVNOTE: The frontend(angular js is not picking up primary datatypes like boolean because of a middleware, so using a anonymous object instead of a DTO with one field.
            return result.Enabled ? Request.CreateResponse(HttpStatusCode.OK, new {flagValue = true}) : Request.CreateResponse(HttpStatusCode.OK, new { flagValue = false });
        }
    }
}
