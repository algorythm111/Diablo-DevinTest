using Datadog.Trace.Annotations;
using Oracle.ManagedDataAccess.Client;
using Serilog;
using System;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace EM.UI.MVC.Helpers
{
    /// <summary>
    /// Helper class with method that can determine if CORS is allowed or not
    /// </summary>
    public class CorsHelper
    {
        private static string allowedHostsFromDb;

        ///<summary>
        /// This method uses to get is CORS allowed based on request host
        /// To have ability to turn off CORS support have to set to empty string CORS_ALLOWED_HOSTS setting in Web.config
        /// If in Web.config CORS_ALLOWED_HOSTS setting is not presented (value is null) method look into DB (EMS_SCHEMA_PROPERTY)
        /// If in web.config CORS_ALLOWED_HOSTS setting is not null allowed hosts takes from this settings (empty string will turn off CORS header for all requests)
        ///</summary>
        /// <returns>Flag is CORS allowed for reqested host</returns>
        [Trace]
        public static bool IsCorsAllowed(ILogger logger)
        {
            logger = logger.ForContext<CorsHelper>();

            var corsAllowed = false;
            var ctx = HttpContext.Current;

            try
            {
                var allowedHostFromAppSettings = ConfigurationManager.AppSettings.Get("CORS_ALLOWED_HOSTS");
                logger.Verbose("[CorsHelper] Allowed Hosts from AppSettings: {allowedHostFromAppSettings}", allowedHostFromAppSettings ?? "NULL");
                var allowedHosts = allowedHostFromAppSettings ?? GetAllowedHostsFromDb(logger);
                logger.Verbose("[CorsHelper] Allowed Hosts: {allowedHosts}", allowedHosts);

                if (!string.IsNullOrEmpty(allowedHosts))
                {
                    var requestHost = ctx.Request.Headers.Get("Host");
                    var requestOrigin = ctx.Request.Headers.Get("Origin");
                    var requestReferer = ctx.Request.UrlReferrer;

                    var allowedHostsList = allowedHosts.Split(';');
                    var host = requestReferer != null ? requestReferer.Host.ToString() : requestHost;

                    logger.Debug("[CorsHelper] requestHost is : {host}", host);

                    if (allowedHostsList.Any(p => IsMatchHosts(host, p, logger)))
                    {
                        logger.Debug("[CorsHelper] Host matched with one of the allowed hosts");
                        corsAllowed = true;
                    }
                }
            }
            catch (Exception e)
            {
                logger.Error(e, "[CorsHelper] Error while read CORS_ALLOWED_HOSTS Schema property");
            }

            return corsAllowed;
        }

        /// <summary>
        /// Retrieve from DataBase (EMS_SCHEMA_PROPERTY) Allowed hosts for CORS. 
        /// </summary>
        /// <returns>String of hosts separated by semicolon </returns>
        [Trace]
        private static string GetAllowedHostsFromDb(ILogger logger)
        {
            if (allowedHostsFromDb == null)
            {
                logger.Debug("[CorsHelper] Reading AllowedHosts from DB");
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
                        logger.Debug("[CorsHelper] AllowedHosts from DB {allowedHostsFromDb}", allowedHostsFromDb);
                    }
                    catch (Exception e)
                    {
                        logger.Error(e, "[CorsHelper] Error while read CORS_ALLOWED_HOSTS Schema property");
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
        [Trace]
        private static bool IsMatchHosts(string host, string pattern, ILogger logger)
        {
            var regExp = new Regex(pattern, RegexOptions.IgnoreCase);
            var result = regExp.IsMatch(host);

            logger.Verbose("[CorsHelper] Checking host {Host} against pattern {HostPattern}. Result : {HostMatchResult}", host, pattern, result);

            return result;
        }
    }
}