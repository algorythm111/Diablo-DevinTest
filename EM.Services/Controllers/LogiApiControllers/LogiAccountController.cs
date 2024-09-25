using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.Services.Attributes;
using EM.Services.Helpers;
using NewRelic.Api.Agent;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers.LogiApiControllers
{
    [RoutePrefix("Logi/account")]
    public class LogiAccountController : BaseController
    {
        private readonly ILogiAccountService _logiAccountService;

        public LogiAccountController(ILogiAccountService logiAccountService)
        {
            _logiAccountService = logiAccountService;
        }

        /// <summary>
        /// Creates a logi account if not exist. Returns session id.
        /// </summary>
        /// <returns>session id</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the account.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(string))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> LogiAccountSession()
        {
            LogiAccountDto account = new LogiAccountDto(SessionVars.LoginID, SessionVars.UserID, SessionVars.CompanyID,
                                                                       SessionVars.RoleID, SessionVars.SecurityLevel, SessionVars.SUID);
            var result = await _logiAccountService.AccountSession(account);
            return !result.IsSuccess ? Request.CreateErrorResponse(System.Net.HttpStatusCode.BadRequest, result.Result) :
                 Request.CreateResponseMessage(result.Result);
        }

        /// <summary>
        /// Creates a logi account if not exist. Returns session token.
        /// </summary>
        /// <returns>session token</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the account.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("sessionToken")]
        [ResponseType(typeof(string))]
        [Transaction(Web = true)]
        [SkipReadOnlyCheck]
        public async Task<HttpResponseMessage> LogiAccountSessionToken()
        {
            LogiAccountDto account = new LogiAccountDto(SessionVars.LoginID, SessionVars.UserID, SessionVars.CompanyID,
                SessionVars.RoleID, SessionVars.SecurityLevel, SessionVars.SUID);
            var result = await _logiAccountService.AccountSessionToken(account);
            return !result.IsSuccess ? Request.CreateErrorResponse(System.Net.HttpStatusCode.BadRequest, result.Result) :
                 Request.CreateResponseMessage(result.Result);
        }

        /// <summary>
        /// Creates a logi account if not exist. Returns a data discovery trusted access token for the current user session.
        /// </summary>
        /// <returns>data discovery token</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the account.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("DataDiscoveryToken")]
        [ResponseType(typeof(string))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> LogiDataDiscoveryToken()
        {
            LogiAccountDto account = new LogiAccountDto(SessionVars.LoginID, SessionVars.UserID, SessionVars.CompanyID,
                SessionVars.RoleID, SessionVars.SecurityLevel, SessionVars.SUID);
            var result = await _logiAccountService.DataDiscoveryToken(account);
            return !result.IsSuccess ? Request.CreateErrorResponse(System.Net.HttpStatusCode.BadRequest, result.Result) :
                 Request.CreateResponseMessage(result.Result);
        }
    }
}
