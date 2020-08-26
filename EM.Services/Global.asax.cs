using Certent.EM.Logging.Standard.Serilog;
using EM.Utilities.Helpers;
using Serilog;
using System;
using System.Configuration;
using System.IO;
using System.Web;

namespace EM.Services
{
    /// <summary>
    /// Main application configuration class
    /// </summary>
    public class Global : System.Web.HttpApplication
    {
        private ILogger _logger;
        private static log4net.ILog _oldLogger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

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

            Log.Logger = SerilogLogBuilder.CreateLogger(
                configBasePath: executingDirectory,
                environmentType: loggingEnvironmentType,
                serilogAppConfigurationFileName: "serilog.app.json");

            _logger = Log.Logger.ForContext<Global>();

            _logger.Information("EM.Services is starting.");
            _oldLogger.Info("EM.Services is starting."); ;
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
            _oldLogger.Info("Begin request");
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
                _logger.Error(lastException, "Unhandled exception caught by global.asax handler.");
                _oldLogger.Error("Unhandled exception caught by global.asax handler.", lastException);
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
            _logger.Information("EM.Services is stopping.");
            _oldLogger.Info("EM.Services is stopping.");
        }
    }
}