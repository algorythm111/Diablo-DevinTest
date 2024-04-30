using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Certent.EM.Logging.Standard.Serilog;
using EM.UI.MVC.Mappings;
using Serilog;

namespace EM.UI.MVC
{
    public class MvcApplication : System.Web.HttpApplication
    {
        private ILogger _logger;

        protected void Application_Start()
        {
            string executingDirectory = Path.Combine(HttpRuntime.BinDirectory, "..");
            string env = ConfigurationManager.AppSettings["Environment"].ToString();
            string companyName = ConfigurationManager.AppSettings["CompanyName"].ToString();
            EnvironmentType loggingEnvironmentType = (env == "Local") ? EnvironmentType.Local : EnvironmentType.Production;

            Log.Logger = SerilogLogBuilder.CreateLogger(
                configBasePath: executingDirectory,
                environmentType: loggingEnvironmentType,
                serilogAppConfigurationFileName: "serilog.app.json");

            _logger = Log.Logger.ForContext<MvcApplication>();

            _logger.ForContext("AppSettings", string.Join(", ", ConfigurationManager.AppSettings.AllKeys.Select(key => key + ": " + ConfigurationManager.AppSettings[key])))
                .Information("EM.UI.MVC is starting...");


            BundleTable.EnableOptimizations = true;
#if DEBUG
            // force minification even in debug mode
            BundleTable.EnableOptimizations = false;
#endif
            _logger.Information("Bundle optimizations = {EnableOptimizations}", BundleTable.EnableOptimizations);

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters, _logger);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles, companyName);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            //to hide mvc response header.  Hides x-aspnetmvc-version
            MvcHandler.DisableMvcResponseHeader = true;

            // SSL configuration to ignore cert errors. CHANGE THIS if we ever move to AWS/Azure
            ServicePointManager.ServerCertificateValidationCallback +=
                (sender, certificate, chain, sslPolicyErrors) =>
                {
                    _logger.Debug("SSL policy errors: {sslPolicyErrors} | Certificate subject: {certSubject} | Certificate issuer: {certIssuer}",
                        sslPolicyErrors, certificate.Subject, certificate.Issuer);
#if DEBUG
                    return true;
#endif
                    return sslPolicyErrors == SslPolicyErrors.None;
                };

            // wire up automapper 
            AutoMapperConfiguration.Configure(_logger);

            // bootstrap data
            Bootstrapper.Initialize();

            System.Web.Helpers.AntiForgeryConfig.SuppressXFrameOptionsHeader = true;
        }

        protected void Application_BeginRequest()
        {

        }

        protected void Application_EndRequest()
        {

        }


        /// <summary>
        /// Fires when the application shuts down (like stopping a website).
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Application_End(object sender, EventArgs e)
        {
            _logger.Information("EM.UI.MVC stopped");
        }
    }
}
