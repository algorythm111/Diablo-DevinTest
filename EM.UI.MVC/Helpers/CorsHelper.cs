using log4net;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace EM.UI.MVC.Helpers
{
    /// <summary>
    /// Helper class with method that can use to determain is CORS alloed or not
    /// </summary>
    public static class CorsHelper
    {
        private static string allowedHostsFromDb;
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        ///<summary>
        /// This method uses to get is CORS allowed based on request host
        /// To have ability to turn off CORS support have to set to empty string CORS_ALLOWED_HOSTS setting in Web.config
        /// If in Web.config CORS_ALLOWED_HOSTS setting is not presented (value is null) method look into DB (EMS_SCHEMA_PROPERTY)
        /// If in web.config CORS_ALLOWED_HOSTS setting is not null allowed hosts takes from this settings (empty string will turn off CORS header for all requests)
        ///</summary>
        /// <returns>Flag is CORS allowed for reqested host</returns>
        public static bool IsCorsAllowed()
        {
            var corsAllowed = false;
            var ctx = HttpContext.Current;

            try
            {
                var allowedHostFromAppSettings = ConfigurationManager.AppSettings.Get("CORS_ALLOWED_HOSTS");
                log.Debug($"[CorsHelper] Allowed Hosts from AppSettings: {allowedHostFromAppSettings ?? "NULL"}");
                var allowedHosts = allowedHostFromAppSettings ?? GetAllowedHostsFromDb();
                log.Debug($"[CorsHelper] Allowed Hosts: {allowedHosts}");

                if (!string.IsNullOrEmpty(allowedHosts))
                {
                    var requestHost = ctx.Request.Headers.Get("Host");
                    var requestOrigin = ctx.Request.Headers.Get("Origin");
                    var requestReferer = ctx.Request.UrlReferrer;

                    var allowedHostsList = allowedHosts.Split(';');
                    var host = requestReferer != null ? requestReferer.Host.ToString() : requestHost;
                    var origin = requestReferer != null ? requestReferer.AbsolutePath.TrimEnd('/') : requestOrigin;

                    log.Debug($"[CorsHelper] requestHost is : {host}");
                    if (allowedHostsList.Any(p => IsMatchHosts(host, p)))
                    {
                        log.Debug("[CorsHelper] Host matched with one of the allowed hosts");
                        corsAllowed = true;
                    }
                }
            }
            catch (Exception e)
            {
                log.Error("[CorsHelper] Error while read CORS_ALLOWED_HOSTS Schema property", e);
            }

            return corsAllowed;
        }

        /// <summary>
        /// Retrieve from DataBase (EMS_SCHEMA_PROPERTY) Allowed hosts for CORS. 
        /// </summary>
        /// <returns>String of hosts separated by semicolon </returns>
        private static string GetAllowedHostsFromDb()
        {
            if (allowedHostsFromDb == null)
            {
                log.Debug("[CorsHelper] Reading AllowedHosts from DB");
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
                        log.Debug($"[CorsHelper] AllowedHosts from DB {allowedHostsFromDb}");
                    }
                    catch (Exception e)
                    {
                        log.Error("[CorsHelper] Error while read CORS_ALLOWED_HOSTS Schema property", e);
                    }
                }
            }

            return allowedHostsFromDb;
        }

        /// <summary>
        /// Uses to match Request host with allowed (RegExp pattern)
        /// </summary>
        /// <param name="host">Request host</param>
        /// <param name="pattern">RegExp pattern</param>
        /// <returns>Returns flag is host and host pattern is matched</returns>
        private static bool IsMatchHosts(string host, string pattern)
        {
            var regExp = new Regex(pattern, RegexOptions.IgnoreCase);
            var result = regExp.IsMatch(host);

            log.Debug($"[CorsHelper] Checking host {host} against pattern {pattern}. Result : {result}");

            return result;
        }
    }
}