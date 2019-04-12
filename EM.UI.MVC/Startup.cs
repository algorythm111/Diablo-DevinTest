using EM.UI.MVC;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartup("MVC", typeof(Startup))]
namespace EM.UI.MVC
{
    public partial class Startup
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        /// <summary>
        /// OWIN configuration
        /// </summary>
        /// <param name="app">Piped in from OWIN</param>
        public void Configuration(IAppBuilder app)
        {
            log.Info("MVC OWIN is starting");
            ConfigureAuth(app);
        }
    }
}