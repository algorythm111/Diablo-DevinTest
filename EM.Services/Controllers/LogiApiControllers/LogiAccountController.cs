using Elasticsearch.Net;
using EM.BusinessLogic.com.netsuite.webservices;
using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.Identity;
using EM.Services.Helpers;
using EM.Services.Providers;
using Microsoft.Extensions.Caching.Memory;
using NewRelic.Api.Agent;
using NHibernate.Mapping;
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

        public LogiAccountController(ILogiAccountService logiAccountService, ISessionProvider sessionProvider)
        {
            _logiAccountService = logiAccountService;
            this.sessionProvider = sessionProvider;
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
        [Transaction(Web = true)]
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
                HttpContext.Current.Items["LogiSessionId"] = result.Result;

                //Ssave logi session to oracle session
                var dbresult = await sessionProvider.UpdateDbSessionAttributes(new List<KeyValuePair<string, object>> { new KeyValuePair<string, object>("LOGISESSIONID", result.Result), }, SessionVars.SessionID);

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
        [Transaction(Web = true)]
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
                SetHttpContextItems("LogiSessionId", result.Result.TryGetValue("LogiSessionId", out sessionId) == true ? sessionId : "");
                SetHttpContextItems("LogiSessionToken", result.Result.TryGetValue("LogiSessionToken", out token) == true ? token : "");

                //Ssave logi session to oracle session
                if (string.IsNullOrWhiteSpace(SessionVars.LogiSessionId) && !string.IsNullOrWhiteSpace(sessionId))
                {
                    var dbresult = await sessionProvider.UpdateDbSessionAttributes(new List<KeyValuePair<string, object>> { new KeyValuePair<string, object>("LOGISESSIONID", sessionId), }, SessionVars.SessionID);
                    RequestContext.Principal.Identity.CreateSessionValues();
                }
            }


            //return result.IsSuccess == true && !string.IsNullOrWhiteSpace(token) ? Request.CreateResponseMessage(token) :
            //   Request.CreateErrorResponse(System.Net.HttpStatusCode.BadRequest, result.ValidationMessages.FirstOrDefault());

            // Note below code is temporarily added for QA testing which be removed once UI integration are done with the APIs

            result.InfoMessages.Add($"SessionId from EM session: {SessionVars.LogiSessionId}");
            return result.IsSuccess == true && !string.IsNullOrWhiteSpace(token) && !string.IsNullOrWhiteSpace(sessionId) ? Request.CreateResponseMessage(result.Result) :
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
