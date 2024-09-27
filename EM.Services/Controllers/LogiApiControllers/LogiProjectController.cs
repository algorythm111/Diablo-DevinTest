using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using NewRelic.Api.Agent;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers.LogiApiControllers
{
    [RoutePrefix("logi/project")]
    public class LogiProjectController : BaseController
    {
        private readonly ILogiProjectService _logiProjectService;
        private readonly ILogiAccountService _logiAccountService;

        public LogiProjectController(ILogiProjectService logiProjectService, ILogiAccountService logiAccountService)
        {
            _logiProjectService = logiProjectService;
            _logiAccountService = logiAccountService;
        }

        /// <summary>
        /// Creates a logi account if not exist. Returns session id.
        /// </summary>
        /// <returns>session id</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the account.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("allReportsFromManaged")]
        [ResponseType(typeof(string))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> GetAllReportsFromManaged()
        {
            //Below account call needs to be removed once Gautam finish mapping Logi Session Id in SessionVars
            LogiAccountDto account = new LogiAccountDto(SessionVars.LoginID, SessionVars.UserID, SessionVars.CompanyID,
                                                                       SessionVars.RoleID, SessionVars.SecurityLevel, SessionVars.SUID);
            var resultSession = await _logiAccountService.AccountSession(account);

            //hard code project id, need to fetch it from Gourav's Logi API when created
            Guid projectId = Guid.Parse("7d5bedbb-130b-4f03-855f-ea26b1a2b757");
            LogiProjectDTO projectRequest = new LogiProjectDTO(projectId);
            var result = await _logiProjectService.GetAllReportsFromManaged(projectRequest, resultSession.Result);

            return Request.CreateResponse(result != null ? result.StatusCode : HttpStatusCode.BadRequest, result);
        }
    }
}
