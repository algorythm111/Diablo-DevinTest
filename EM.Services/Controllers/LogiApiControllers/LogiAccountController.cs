using EM.BusinessLogic.Interfaces;
using EM.Services.Attributes;
using EM.Services.Helpers;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers.LogiApiControllers
{
    [RoutePrefix("Logi/account")]
    public class LogiAccountController : BaseController
    {
        private readonly ILogiAccountService _logiAccountService;


        [Route("getAccount")]
        public IEnumerable<string> GetAccount()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/Account/5
        public string Get(int id)
        {
            return "value";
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
        [SkipURLCheck]
        [Transaction(Web = true)]
        public HttpResponseMessage LogiAccountSession()
        {
            var result = _logiAccountService.LogiAccountSession(SessionVars.LoginID, SessionVars.CompanyID, SessionVars.RoleID, SessionVars.SecurityLevel);
            return !result.Successful
            ? CreateErrorResponse(result.Errors)
                   : Request.CreateResponseMessage(result);
        }

        // PUT: api/Account/5
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE: api/Account/5
        public void Delete(int id)
        {
        }
    }
}
