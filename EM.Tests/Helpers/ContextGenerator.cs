using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Web.Http.Controllers;
using EM.Entities;
using EM.Identity.Claims;
using EM.Services.Helpers;
using EM.Utilities.Extensions;

namespace EM.Tests.Helpers
{
    public class ContextGenerator
    {
        private string _fakeUrl = @"http://localtesting";

        public string RequestUrl
        {
            get { return _fakeUrl; }
            set { _fakeUrl = value; }
        }

        private string _userHost = "127.0.0.1";

        public string UserHost
        {
            get { return _userHost; }
            set { _userHost = value; }
        }

        public HttpControllerContext GenerateControllerContext(string suid)
        {
            var context = new HttpControllerContext();
            var reqContext = new HttpRequestContext();
            var config = new HttpConfiguration();
            var request = new HttpRequestMessage();

            // generate SessionVar data to stuff into the request
            var claims = new List<Claim>();
            claims.Add(new Claim(CustomClaimTypes.SUID,suid));
            var id = new ClaimsIdentity(claims,"UnitTestAuth");
            var enrichedId = id.Enrich();
            var sessionVars = enrichedId.CreateSessionValues();

            // since we aren't going through OWIN, go fish out the userid
            using (var dbContext = new OracleContext())
            {
                var session = dbContext.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                if (session != null)
                {
                    var userid = session.BS__EMS_USER.USERID.ToInt();
                    sessionVars.UserID = userid;
                }
            }

            // fab up a request to hold an IP
            dynamic fake = new ExpandoObject();
            fake.Request = new ExpandoObject();
            fake.Request.UserHostAddress = UserHost;

            request.RequestUri = new Uri(RequestUrl);
            request.Properties.Add("MS_HttpConfiguration",config);
            request.Properties.Add("MS_HttpContext", fake);
            request.Properties.Add("SessionVars", sessionVars);
            
            ClaimsPrincipal principal = new ClaimsPrincipal(enrichedId);
            reqContext.Principal = principal;

            context.Request = request;
            context.RequestContext = reqContext;
            return context;

        }

        public HttpControllerContext GenerateEmptyControllerContext()
        {
            var context = new HttpControllerContext();
            var reqContext = new HttpRequestContext();
            var config = new HttpConfiguration();
            var request = new HttpRequestMessage();

            // fab up a request to hold an IP
            dynamic fake = new ExpandoObject();
            fake.Request = new ExpandoObject();
            fake.Request.UserHostAddress = UserHost;

            request.RequestUri = new Uri(RequestUrl);
            request.Properties.Add("MS_HttpConfiguration", config);
            request.Properties.Add("MS_HttpContext", fake);

            context.Request = request;
            context.RequestContext = reqContext;
            return context;
        }
    }
}
