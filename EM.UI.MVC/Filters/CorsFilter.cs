using log4net;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace EM.UI.MVC.Filters
{   
    /// <summary>
    /// Class that uses for manage CORS headers in response for incoming requests
    /// </summary>
    public class CorsFilter: ActionFilterAttribute
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        ///<summary>
        /// This method adds CORS headers to response based on request host
        /// To have ability to turn off CORS support have to set to empty string CORS_ALLOWED_HOSTS setting in Web.config
        /// If in Web.config CORS_ALLOWED_HOSTS setting is not presented (value is null) method look into DB (EMS_SCHEMA_PROPERTY)
        /// If in web.config CORS_ALLOWED_HOSTS setting is not null allowed hosts takes from this settings (empty string will turn off CORS header for all requests)
        ///</summary>
        ///<param name="filterContext"></param>
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var corsAllowed = Helpers.CorsHelper.IsCorsAllowed();
            var ctx = filterContext.HttpContext;
            if (corsAllowed)
            {
                var requestHost = ctx.Request.Headers.Get("Host");
                var requestOrigin = ctx.Request.Headers.Get("Origin");
                var requestReferer = ctx.Request.UrlReferrer;

                var host = requestReferer != null ? requestReferer.Host.ToString() : requestHost;
                var origin = requestReferer != null ? requestReferer.AbsoluteUri.TrimEnd('/') : requestOrigin;
                var allowOrigin = origin ?? host;

                log.Debug($"[CorsFilter] requestHost is : {host}");

                if (allowOrigin != null)
                {
                    ctx.Response.Headers.Add("Access-Control-Allow-Origin", allowOrigin);
                    ctx.Response.Headers.Add("Access-Control-Allow-Headers", "*");
                    ctx.Response.Headers.Add("Access-Control-Allow-Method", "*");
                    ctx.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
                }

                var pattern = "\\.certent.com$|\\.tdameritrade.com$";
                var regExp = new Regex(pattern);
                if (regExp.IsMatch(requestHost))
                {
                    foreach (var key in ctx.Response.Cookies.AllKeys)
                    {
                        var cookie = ctx.Response.Cookies[key];
                        cookie.Domain = "certent.com";
                    }
                }

            }
            else
            {
                ctx.Response.Headers.Add("X-Frame-Options", "SAMEORIGIN");
            }

            base.OnActionExecuted(filterContext);
        }

    }
}