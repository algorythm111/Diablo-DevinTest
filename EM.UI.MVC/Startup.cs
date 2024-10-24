using EM.UI.MVC;
using EM.UI.MVC.Helpers;
using EM.Utilities.Middleware;
using Microsoft.Owin;
using Datadog.Trace.Annotations;
using Owin;
using Serilog;
using System;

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
            CSPHelper cspHelper = new CSPHelper();

            app.Use((context, next) =>
            {
                if (cspHelper.Active)
                {
                    // Certain pages (currently Syncfusion ej2 and Help) require the use of inline styles 
                    string path = context.Request.Uri.AbsolutePath;
                    bool allowUnsafeAttributesInCsp = path.StartsWith("/em/help", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(path, "/em/Reports/Loader", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(path, "/em/Edit/Document", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(path, "/em/Administration/FileManager/Index", StringComparison.OrdinalIgnoreCase);

                    context.Set("CSPNonce", cspHelper.Nonce);
                    context.Response.Headers.Add("Content-Security-Policy", new[] { cspHelper.GetCSP(allowUnsafeAttributesInCsp) });
                    context.Response.Headers.Add("Content-Security-Policy-Report-Only", new[] { cspHelper.GetCSPRO(allowUnsafeAttributesInCsp) });
                }
                return next();
            });
        }
    }
}