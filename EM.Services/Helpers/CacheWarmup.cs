using System.Reflection;
using System.Web.Hosting;
using EM.Entities;
using log4net;
using NewRelic.Api.Agent;

namespace EM.Services.Helpers
{
    /// <summary>
    /// You need to configure IIS to call this:
    /// http://weblogs.asp.net/scottgu/auto-start-asp-net-applications-vs-2010-and-net-4-0-series
    /// http://weblogs.asp.net/gunnarpeipman/asp-net-4-0-how-to-use-application-warm-up-class
    /// </summary>
    public class CacheWarmup : IProcessHostPreloadClient
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Overriden entry point that IIS should talk to
        /// </summary>
        /// <param name="parameters"></param>
        [Transaction]
        public void Preload(string[] parameters)
        {
            log.Debug("Warm up initializer firing");
            using (var context = new OracleContext())
            {
                context.Database.Initialize(false);
            }
        }
    }
}