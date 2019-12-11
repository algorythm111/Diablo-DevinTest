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

    //TODO:OP:DL:Please, fill up empty sections for comments.    
    /// <summary>
    /// 
    /// </summary>
    public class CorsFilter: ActionFilterAttribute
    {
        private static string allowedHostsFromDb;
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        ///<summary>
        /// This method adds CORS headers to response based on request host
        /// To have ability to turn off CORS support have to set to empty string CORS_ALLOWED_HOSTS setting in Web.config
        /// If in Web.config CORS_ALLOWED_HOSTS setting is not presented (value is null) method look into DB (EMS_SCHEMA_PROPERTY)
        ///If in web.config CORS_ALLOWED_HOSTS setting is not null allowed hosts takes from this settings (empty string will turn off CORS header for all requests)
        ///</summary>
        ///<param name="filterContext"></param>
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            try
            {
                var allowedHostFromAppSettings = ConfigurationManager.AppSettings.Get("CORS_ALLOWED_HOSTS");
                log.Debug($"[CorsFilter] Allowed Hosts from AppSettings: {allowedHostFromAppSettings ?? "NULL"}");
                var allowedHosts = allowedHostFromAppSettings ?? GetAllowedHostsFromDb();
                log.Debug($"[CorsFilter] Allowed Hosts: {allowedHosts}");
                var corsAllowed = false;
                if (!string.IsNullOrEmpty(allowedHosts))
                {
                    var requestHost = filterContext.HttpContext.Request.Headers.Get("Host");
                    var requestOrigin = filterContext.HttpContext.Request.Headers.Get("Origin");
                    var allowedHostsList = allowedHosts.Split(';');
                    log.Debug($"[CorsFilter] requestHost is : {requestHost}");
                    if (allowedHostsList.Any(p => IsMatchHosts(requestHost, p)))
                    {
                        log.Debug("[CorsFilter] Host matched with one of the allowed hosts");
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", requestOrigin);
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Headers", "*");
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Method", "*");
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
                        corsAllowed = true;
                    }
                }
                if (!corsAllowed)
                {
                    filterContext.HttpContext.Response.Headers.Add("X-Frame-Options", "SAMEORIGIN");
                }
            }
            catch(Exception e)
            {
                log.Error("[CorsFilter] Error while read CORS_ALLOWED_HOSTS Schema property", e);
            }

            base.OnActionExecuted(filterContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static string GetAllowedHostsFromDb()
        {
            if (allowedHostsFromDb == null)
            {
                log.Debug("[CorsFilter] Reading AllowedHosts from DB");
                var connectionString = ConfigurationManager.ConnectionStrings["OracleContext"]?.ConnectionString;
                if (connectionString != null)
                {
                    var sql = "SELECT VALUE FROM EMS_SCHEMA_PROPERTY WHERE NAME = 'CORS_ALLOWED_HOSTS'";
                    try
                    {
                        using (var con = new OracleConnection(connectionString))
                        {
                            con.Open();
                            using (var cmd = new OracleCommand(sql, con))
                            {
                                var res = cmd.ExecuteScalar();
                                if (res != null)
                                {
                                    allowedHostsFromDb = res.ToString();
                                }
                            }
                        }
                        log.Debug($"[CorsFilter] AllowedHosts from DB {allowedHostsFromDb}");
                    }
                    catch (Exception e)
                    {
                        log.Error("[CorsFilter] Error while read CORS_ALLOWED_HOSTS Schema property", e);
                    }
                }
            }

            return allowedHostsFromDb;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="host"></param>
        /// <param name="pattern"></param>
        /// <returns></returns>
        private static bool IsMatchHosts(string host, string pattern)
        {
            var regExp = new Regex(pattern, RegexOptions.IgnoreCase);
            var result = regExp.IsMatch(host);

            log.Debug($"[CorsFilter] Checking host {host} against pattern {pattern}. Result : {result}");

            return result;
        }
    }
}