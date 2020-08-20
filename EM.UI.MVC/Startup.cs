using EM.UI.MVC;
using Microsoft.Owin;
using Owin;
using Serilog;

[assembly: OwinStartup("MVC", typeof(Startup))]
namespace EM.UI.MVC
{
    public partial class Startup
    {
        private readonly Serilog.ILogger _logger = Log.Logger.ForContext<Startup>();

        /// <summary>
        /// OWIN configuration
        /// </summary>
        /// <param name="app">Piped in from OWIN</param>
        public void Configuration(IAppBuilder app)
        {
            _logger.Information("MVC OWIN is starting");
            ConfigureAuth(app);
        }
    }
}