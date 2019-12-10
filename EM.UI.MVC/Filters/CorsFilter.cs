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
        private static string allowedHostsFromDb;
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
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
                    var url = filterContext.HttpContext.Request.UrlReferrer ?? filterContext.HttpContext.Request.Url;
                    if (url != null)
                    {
                        var referHost = url.Host;
                        var referUri = url.AbsoluteUri.ToLower().TrimEnd('/');
                        var allowedHostsList = allowedHosts.Split(';');
                        log.Debug($"[CorsFilter] referHost is : {referHost}");
                        if (allowedHostsList.Any(p => IsMatchHosts(referHost, p)))
                        {
                            log.Debug("[CorsFilter] Host matched with one of the allowed hosts");
                            filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", referUri);
                            filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Headers", "*");
                            filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Method", "*");
                            filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
                            corsAllowed = true;
                        }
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

        private static bool IsMatchHosts(string host, string pattern)
        {
            var regExp = new Regex(pattern, RegexOptions.IgnoreCase);
            var result = regExp.IsMatch(host);

            log.Debug($"[CorsFilter] Checking host {host} against pattern {pattern}. Result : {result}");

            return result;
        }
    }
}