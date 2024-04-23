using EM.UI.MVC;
using EM.UI.MVC.Helpers;
using EM.Utilities.Middleware;
using Microsoft.Owin;
using NewRelic.Api.Agent;
using Owin;
using Serilog;
using System.Web;
using System.Web.Mvc;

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
            CSPHelper cspHelper = new CSPHelper();

            app.Use((context, next) =>
            {
                if (cspHelper.Active)
                {
                    context.Set("ScriptNonce", cspHelper.Nonce);
                    context.Response.Headers.Add("Content-Security-Policy", new[] { string.Format(cspHelper.GetCSP()) });
                    context.Response.Headers.Add("Content-Security-Policy-Report-Only", new[] { string.Format(cspHelper.GetCSPRO()) });
                }
                return next();
            });
        }
    }
}

public static class NonceHelper
{
    public static IHtmlString ScriptNonce(this HtmlHelper helper)
    {
        var owinContext = helper.ViewContext.HttpContext.GetOwinContext();
        return new HtmlString(owinContext.Get<string>("ScriptNonce"));
    }
}