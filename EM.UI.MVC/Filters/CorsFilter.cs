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

    //TODO:OP:DL:Please, add a detailed comments in here, on why things done in this particular fashion.
    // Example : this line - var allowedHosts = allowedHostFromAppSettings ?? GetAllowedHostsFromDb();
    public class CorsFilter: ActionFilterAttribute
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        ///<summary>
        /// This method adds CORS headers to response based on request host
        /// To have ability to turn off CORS support have to set to empty string CORS_ALLOWED_HOSTS setting in Web.config
        /// If in Web.config CORS_ALLOWED_HOSTS setting is not presented (value is null) method look into DB (EMS_SCHEMA_PROPERTY)
        ///If in web.config CORS_ALLOWED_HOSTS setting is not null allowed hosts takes from this settings (empty string will turn off CORS header for all requests)
        ///</summary>
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var corsAllowed = Helpers.CorsHelper.GetIsCorsAllowed();
            var ctx = filterContext.HttpContext;
            if (corsAllowed)
            {
                var requestHost = ctx.Request.Headers.Get("Host");
                var requestOrigin = ctx.Request.Headers.Get("Origin");
                var requestReferer = ctx.Request.UrlReferrer;

                var host = requestReferer != null ? requestReferer.Host.ToString() : requestHost;
                var origin = requestReferer != null ? requestReferer.AbsolutePath.TrimEnd('/') : requestOrigin;

                log.Debug($"[CorsFilter] requestHost is : {host}");

                ctx.Response.Headers.Add("Access-Control-Allow-Origin", origin);
                ctx.Response.Headers.Add("Access-Control-Allow-Headers", "*");
                ctx.Response.Headers.Add("Access-Control-Allow-Method", "*");
                ctx.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
 
            }
            if (!corsAllowed)
            {
                ctx.Response.Headers.Add("X-Frame-Options", "SAMEORIGIN");
            }

            base.OnActionExecuted(filterContext);
        }

    }
}