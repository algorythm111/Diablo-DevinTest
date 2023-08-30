using Hangfire.Logging;
using Serilog;

namespace EM.Services.HangfireLogging
{
    /// <summary>
    /// LogProvider for Hangfire
    /// </summary>
    public class HangfireLogProvider : ILogProvider
    {
        /// <summary>
        /// Returns custom logger
        /// </summary>
        /// <param name="name">Name of logger</param>
        public ILog GetLogger(string name)
        {
            // Create a new instance of CustomHangfireLogger with the given name
            return new HangfireLogger() { Name = name };
        }
    }
}