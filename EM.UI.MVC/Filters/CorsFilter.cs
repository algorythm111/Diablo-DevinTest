
using System.Configuration;
using System.Linq;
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
                    var referUri = filterContext.HttpContext.Request.UrlReferrer.AbsoluteUri.ToLower().TrimEnd('/');
                    var allowedHostsList = allowedHosts.Split(';');
                    if (allowedHostsList.Any(x => x == referUri))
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
                    const string sql = "SELECT VALUE FROM EMS_SCHEMA_PROPERTY WHERE NAME = 'CORS_ALLOWED_HOSTS'";
                    using (var con = new OracleConnection(connectionString))
                    {
                        con.Open();
                        try
                        {
                            using (var dbCmd = new OracleCommand(sql, con))
                            {
                                var res = dbCmd.ExecuteScalar();
                                if (res != null)
                                {
                                    allowedHostsFromDb = res.ToString();
                                }
                            }
                        }
                        finally
                        {
                            con.Close();
                        }
                    }
                }
            }

            return allowedHostsFromDb;
        }
    }
}