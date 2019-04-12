using System;

namespace EM.Services
{
    /// <summary>
    /// Main application configuration class
    /// </summary>
    public class Global : System.Web.HttpApplication
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Fires on appstart before anything else
        /// </summary>
        /// <param name="sender">IIS</param>
        /// <param name="e">args</param>
        protected void Application_Start(object sender, EventArgs e)
        {
            log.Info("EM.Services is starting.");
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
                log.Error("Unhandled exception caught by global.asax handler.", lastException);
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
            log.Info("EM.Services is stopping.");
        }
    }
}