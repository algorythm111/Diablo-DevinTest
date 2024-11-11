using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.Services.Attributes;
using EM.LogiServices.Common;
using EM.Services.Helpers;
using EM.Services.Providers;
using Datadog.Trace.Annotations;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers.LogiApiControllers
{
    [RoutePrefix("Logi/account")]
    public class LogiAccountController : BaseController
    {
        private readonly ILogiAccountService _logiAccountService;
        private readonly ISessionProvider sessionProvider;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;

        public LogiAccountController(ILogiAccountService logiAccountService, ISessionProvider sessionProvider,
            ILogiAPIUserSessionManagement logiAPIUserSessionManagement)
        {
            _logiAccountService = logiAccountService;
            this.sessionProvider = sessionProvider;
            _logiAPIUserSessionManagement = logiAPIUserSessionManagement;
        }

        /// <summary>
        /// Creates a logi account if not exist. Returns session id. NOTE: As of now this is only for QA testing
        /// </summary>
        /// <returns>session id</returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered when creating the account.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("GetLogiSession")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> LogiAccountSession()
        {
            if (!string.IsNullOrWhiteSpace(SessionVars.LogiSessionId))
            {
                return Request.CreateResponseMessage(SessionVars.LogiSessionId);
            }

            LogiAccountDto account = new LogiAccountDto(SessionVars.LoginID, SessionVars.UserID, SessionVars.CompanyID,
                                                                       SessionVars.RoleID, SessionVars.SecurityLevel, SessionVars.SUID);
            var result = await _logiAccountService.AccountSession(account);

            if (result.IsSuccess)
            {
                // Saving them to Current httpContext so that later down at Logi service project we can fetch and use them
                HttpContext.Current.Items[LogiConstants.LOGISESSIONID] = result.Result;

                //Ssave logi session to oracle session
                var dbresult = await sessionProvider.UpdateDbSessionAttributes(new List<KeyValuePair<string, object>> { new KeyValuePair<string, object>(LogiConstants.LOGISESSIONID, result.Result), }, SessionVars.SessionID);

                RequestContext.Principal.Identity.CreateSessionValues();
            }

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
        [Trace]
        [SkipReadOnlyCheck]
        public async Task<HttpResponseMessage> LogiAccountSessionToken()
        {
            LogiAccountDto account = new LogiAccountDto(SessionVars.LoginID, SessionVars.UserID, SessionVars.CompanyID,
                SessionVars.RoleID, SessionVars.SecurityLevel, SessionVars.SUID);
            var result = await _logiAccountService.AccountSessionToken(account, SessionVars.LogiSessionId);
            string token = string.Empty;
            string sessionId = string.Empty;

            if (result.IsSuccess)
            {
                // Saving them to Current httpContext so that later down at Logi service project we can fetch and use them
                SetHttpContextItems(LogiConstants.LOGISESSIONID, result.Result.TryGetValue(LogiConstants.LOGISESSIONID, out sessionId) ? sessionId : "");
                SetHttpContextItems(LogiConstants.LOGISESSIONTOKEN, result.Result.TryGetValue(LogiConstants.LOGISESSIONTOKEN, out token) ? token : "");

                //Save logi session to oracle session
                if (!string.IsNullOrWhiteSpace(sessionId))
                {
                    var dbresult = await sessionProvider.UpdateDbSessionAttributes(new List<KeyValuePair<string, object>> { new KeyValuePair<string, object>(LogiConstants.LOGISESSIONID, sessionId), }, SessionVars.SessionID);
                    RequestContext.Principal.Identity.CreateSessionValues();
                }
            }
            
            return result.IsSuccess && !string.IsNullOrWhiteSpace(token) ? Request.CreateResponseMessage(token) :
               Request.CreateErrorResponse(System.Net.HttpStatusCode.BadRequest, result.ValidationMessages.FirstOrDefault());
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
        [Trace]
        public async Task<HttpResponseMessage> LogiDataDiscoveryToken()
        {
            LogiAccountDto account = new LogiAccountDto(SessionVars.LoginID, SessionVars.UserID, SessionVars.CompanyID,
                SessionVars.RoleID, SessionVars.SecurityLevel, SessionVars.SUID);
            var result = await _logiAccountService.DataDiscoveryToken(account, SessionVars.DataDiscoverySessionId);
            string dataDiscoverySessionId = string.Empty;
            string dataDiscoverySessionToken = string.Empty;
            if (result.IsSuccess)
            {
                SetHttpContextItems(LogiConstants.DATADISCOVERYSESSIONID, result.Result.TryGetValue(LogiConstants.DATADISCOVERYSESSIONID, out dataDiscoverySessionId) ? dataDiscoverySessionId : "");
                SetHttpContextItems(LogiConstants.DATADISCOVERYSESSIONTOKEN, result.Result.TryGetValue(LogiConstants.DATADISCOVERYSESSIONTOKEN, out dataDiscoverySessionToken) ? dataDiscoverySessionToken : "");
                
                if (!string.IsNullOrWhiteSpace(dataDiscoverySessionId))
                {
                    var dbresult = await sessionProvider.UpdateDbSessionAttributes(new List<KeyValuePair<string, object>> { new KeyValuePair<string, object>(LogiConstants.DATADISCOVERYSESSIONID, dataDiscoverySessionId), }, SessionVars.SessionID);
                    RequestContext.Principal.Identity.CreateSessionValues();
                }
            }
            return result.IsSuccess && !string.IsNullOrWhiteSpace(dataDiscoverySessionToken) ? Request.CreateResponseMessage(dataDiscoverySessionToken) :
               Request.CreateErrorResponse(System.Net.HttpStatusCode.BadRequest, result.ValidationMessages.FirstOrDefault());
        }

        /// <summary>
        /// Keeps the Logi Session Alive by calling Logi's Managed Dashboard Keep session alive api.
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("KeepAliveLogiSession")]
        [ResponseType(typeof(string))]
        [Trace]
        public async Task<HttpResponseMessage> KeepAliveLogiSession()
        {
            var result = await _logiAPIUserSessionManagement.KeepAlive(SessionVars.LogiSessionId);
            return !result.IsSuccess ? Request.CreateErrorResponse(System.Net.HttpStatusCode.BadRequest, result.Errors[0].ExceptionMessage) :
                 Request.CreateResponseMessage(result);
        }
    }
}
