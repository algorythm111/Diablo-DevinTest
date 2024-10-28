using EM.DTO.CSP;
using Datadog.Trace.Annotations;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Logging for Content Security Policy Report Only
    /// </summary>
    [RoutePrefix("csp")]
    public class ContentSecurityPolicyController : BaseController
    {
        private static readonly Serilog.ILogger _logger = Serilog.Log.ForContext<ContentSecurityPolicyController>();

        /// <summary>
        /// Create CSP error report
        /// </summary>
        /// <response code="200">OK</response>
        [AllowAnonymous]
        [Route("CSPErrorReport")]
        [HttpPost]
        [Trace]
        public HttpResponseMessage CSPErrorReport(CSPErrorReportDTO cspReport)
        {
            _logger.Warning("[CSPErrorReport] {@CSPErrorReportDTO}", cspReport);
            return Request.CreateResponse(HttpStatusCode.OK);
        }
    }
}