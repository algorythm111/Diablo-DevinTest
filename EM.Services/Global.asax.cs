using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using Certent.EM.Logging.Standard.Serilog;
using EM.Services.Helpers;
using Serilog;

namespace EM.Services
{
    /// <summary>
    /// Main application configuration class
    /// </summary>
    public class Global : System.Web.HttpApplication
    {
        private ILogger _logger;

        /// <summary>
        /// Fires on appstart before anything else
        /// </summary>
        /// <param name="sender">IIS</param>
        /// <param name="e">args</param>
        protected void Application_Start(object sender, EventArgs e)
        {
            string executingDirectory = Path.Combine(HttpRuntime.BinDirectory, "..");
            string env = ConfigurationManager.AppSettings["Environment"].ToString();
            EnvironmentType loggingEnvironmentType = (env == "Local") ? EnvironmentType.Local : EnvironmentType.Production;

            string syncfusionLicense = ConfigurationManager.AppSettings["Syncfusion_License"];
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(syncfusionLicense);

            Log.Logger = SerilogLogBuilder.CreateLogger(
                configBasePath: executingDirectory,
                environmentType: loggingEnvironmentType,
                serilogAppConfigurationFileName: "serilog.app.json");

            _logger = Log.Logger.ForContext<Global>();

            _logger.ForContext("AppSettings", string.Join(", ", ConfigurationManager.AppSettings.AllKeys.Select(key => key + ": " + ConfigurationManager.AppSettings[key])))
                .Information("EM.Services is starting...");

            SyncfusionHelper.InitializeDictionaries();
        }

        /// <summary>
        /// Fires everytime a new session is started
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Session_Start(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Fires every time the ASP runtime receives a request.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Fires every time the ASP runtime receives an authentication request. May not apply to OAuth
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Global event when unhandled exceptions happen.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Application_Error(object sender, EventArgs e)
        {
            // ignore cancellation errors as these fire when a browser moves on without waiting for a response
            var lastException = Server.GetLastError().GetBaseException();
            if (lastException.Message != "The operation was canceled.")
            {
                _logger?.Error(lastException, "Unhandled exception caught by global.asax handler.");
            }
        }

        /// <summary>
        /// Fires when an ASP session terminates
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Session_End(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Fires when the application shuts down (like stopping a website).
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Application_End(object sender, EventArgs e)
        {
            _logger?.Information("EM.Services stopped");
        }
    }
}