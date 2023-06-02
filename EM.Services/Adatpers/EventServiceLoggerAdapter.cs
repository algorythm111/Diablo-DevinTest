using Certent.EM.AppMonitoring;
using Microsoft.Extensions.Logging;
using System;
using NewRelic.Api.Agent;

namespace EM.Services.Adatpers
{
    internal class EventServiceLoggerAdapter : IEventServiceLoggerAdapter
    {
        private readonly ILogger<EventServiceLoggerAdapter> _logger;

        public EventServiceLoggerAdapter(ILogger<EventServiceLoggerAdapter> logger)
        {
            _logger = logger;
        }

        [Transaction]
        public void LogError(Exception ex, string message = null)
        {
            _logger.LogError(ex, "Event Service: {Msg}", message);
        }

        [Transaction]
        public void LogError(string message)
        {
            _logger.LogError("Event Service: {Msg}", message);
        }

        [Transaction]
        public void LogWarning(string message)
        {
            _logger.LogWarning("Event Service: {Msg}", message);
        }
    }
}