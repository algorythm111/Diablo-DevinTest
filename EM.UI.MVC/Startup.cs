using EM.UI.MVC;
using EM.Utilities.Middleware;
using Microsoft.Owin;
using Datadog.Trace.Annotations;
using Owin;
using Serilog;

[assembly: OwinStartup("MVC", typeof(Startup))]
namespace EM.UI.MVC
{
    public partial class Startup
    {
        private readonly ILogger _logger = Log.Logger.ForContext<Startup>();

        /// <summary>
        /// OWIN configuration
        /// </summary>
        /// <param name="app">Piped in from OWIN</param>
        [Trace]
        public void Configuration(IAppBuilder app)
        {
            _logger.Information("MVC OWIN is starting...");
            ConfigureAuth(app);
            app.Use<LoggingMiddleware>();
            app.AddContentSecurityPolicy();
        }
    }
}