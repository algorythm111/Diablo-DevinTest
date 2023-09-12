using Hangfire.Logging;
using Serilog;
using Serilog.Context;
using System;

namespace EM.Services.HangfireLogging
{
    /// <summary>
    /// Custom implementation of logger for Hangfire
    /// </summary>
    public class HangfireLogger : ILog
    {
        private static readonly ILogger _logger = Serilog.Log.ForContext<HangfireLogger>();

        /// <summary>
        /// Logger Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Log message
        /// </summary>
        /// <param name="logLevel">Logging level</param>
        /// <param name="messageFunc">Return message</param>
        /// <param name="exception">Exception, default = null</param>
        public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception = null)
        {
            if (messageFunc == null)
            {
                return logLevel >= LogLevel.Trace;
            }

            using (LogContext.PushProperty("Name", Name))
            {
                switch (logLevel)
                {
                    case LogLevel.Trace:
                    case LogLevel.Debug:
                        _logger.Verbose(messageFunc());
                        return true;
                    case LogLevel.Info:
                        _logger.Information(messageFunc());
                        return true;
                    case LogLevel.Warn:
                        _logger.Warning(messageFunc());
                        return true;
                    case LogLevel.Error:
                        _logger.Error(exception, messageFunc());
                        return true;
                    case LogLevel.Fatal:
                        _logger.Fatal(exception, messageFunc());
                        return true;
                    default:
                        return false;
                }
            }
        }
    }
}