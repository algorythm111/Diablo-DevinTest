using Certent.EM.AppMonitoring;
using Microsoft.Extensions.Logging;
using System;
using Datadog.Trace.Annotations;

namespace EM.Services.Adatpers
{
    internal class EventServiceLoggerAdapter : IEventServiceLoggerAdapter
    {
        private readonly ILogger<EventServiceLoggerAdapter> _logger;

        public EventServiceLoggerAdapter(ILogger<EventServiceLoggerAdapter> logger)
        {
            _logger = logger;
        }

        [Trace]
        public void LogError(Exception ex, string message = null)
        {
            _logger.LogError(ex, "Event Service: {Msg}", message);
        }

        [Trace]
        public void LogError(string message)
        {
            _logger.LogError("Event Service: {Msg}", message);
        }

        [Trace]
        public void LogWarning(string message)
        {
            _logger.LogWarning("Event Service: {Msg}", message);
        }
    }
}