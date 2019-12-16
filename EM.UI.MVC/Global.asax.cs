using System;
using System.Net;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using EM.UI.MVC.Mappings;

namespace EM.UI.MVC
{
    public class MvcApplication : System.Web.HttpApplication
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        protected void Application_Start()
        {
            log.Info("EM.UI.MVC is starting");
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            // SSL configuration to ignore cert errors. CHANGE THIS if we ever move to AWS/Azure
            ServicePointManager.ServerCertificateValidationCallback +=
                (sender, certificate, chain, sslPolicyErrors) =>
                {
                    log.Debug("SSL policy errors: " + sslPolicyErrors + " | Certificate subject: " + certificate.Subject + " | Certificate issuer: " + certificate.Issuer);
                    return true;
                };

            // wire up automapper 
            AutoMapperConfiguration.Configure();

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
            log.Info("EM.UI.MVC is stopping.");
        }
    }
}
