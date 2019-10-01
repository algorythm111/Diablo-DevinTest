
using System;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using Oracle.ManagedDataAccess.Client;

namespace EM.UI.MVC.Filters
{
    public class CorsFilter: ActionFilterAttribute
    {
        private static string allowedHostsFromDb;
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var allowedHosts = GetAllowedHostsFromDb() ?? ConfigurationManager.AppSettings.Get("CORS_ALLOWED_HOSTS");
            if (!string.IsNullOrEmpty(allowedHosts))
            {
                if (filterContext.HttpContext.Request.UrlReferrer != null)
                {
                    var referHost = filterContext.HttpContext.Request.UrlReferrer.Host;
                    var referUri = filterContext.HttpContext.Request.UrlReferrer.AbsoluteUri.ToLower().TrimEnd('/');
                    var allowedHostsList = allowedHosts.Split(';');
                    if (allowedHostsList.Any(p => IsMatchHosts(referHost, p)))
                    {
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", referUri);
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Headers", "*");
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Method", "*");
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
                    }
                }
            }
            base.OnActionExecuted(filterContext);
        }

        private static string GetAllowedHostsFromDb()
        {
            if (allowedHostsFromDb == null)
            {
                var connectionString = ConfigurationManager.ConnectionStrings["OracleContext"]?.ConnectionString;
                if (connectionString != null)
                {
                    var schemaName = Environment.MachineName.ToUpper();
                    const string sql = @"
                        SELECT
                          NVL(v.VALUE, n.DEFAULTVALUE) VALUE
                        FROM ems_schema_property_mast_name n
                        LEFT JOIN ems_schema_property_mast_value v
                             ON n.SCHEMAPROPERTYNAMEID = v.SCHEMAPROPERTYNAMEID
                             AND upper(v.SCHEMANAME) = :schemaname
                        WHERE n.NAME = 'CORS_ALLOWED_HOSTS'
                    ";
                    using (var con = new OracleConnection(connectionString))
                    {
                        con.Open();
                        using (var cmd = new OracleCommand(sql, con))
                        {
                            var parameter = cmd.CreateParameter();
                            parameter.ParameterName = "schemaname";
                            parameter.Value = schemaName;
                            cmd.Parameters.Add(parameter);
                            var res = cmd.ExecuteScalar();
                            if (res != null)
                            {
                                allowedHostsFromDb = res.ToString();
                            }
                        }
                    }
                }
            }

            return allowedHostsFromDb;
        }

        private static bool IsMatchHosts(string host, string pattern)
        {
            var regExp = new Regex(pattern, RegexOptions.IgnoreCase);
            return regExp.IsMatch(host);
        }
    }
}