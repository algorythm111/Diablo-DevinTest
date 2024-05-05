using EM.UI.MVC;
using EM.Utilities.Middleware;
using Microsoft.Owin;
using NewRelic.Api.Agent;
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
        [Transaction]
        public void Configuration(IAppBuilder app)
        {
            _logger.Information("MVC OWIN is starting...");
            ConfigureAuth(app);
            app.Use<LoggingMiddleware>();
        }
    }
}