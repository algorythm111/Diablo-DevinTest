using Certent.EM.AppMonitoring;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Adatpers
{
    internal class EventServiceLoggerAdapter : IEventServiceLoggerAdapter
    {
        private readonly ILogger<EventServiceLoggerAdapter> _logger;

        public EventServiceLoggerAdapter(ILogger<EventServiceLoggerAdapter> logger)
        {
            _logger = logger;
        }

        public void LogError(Exception ex, string message = null)
        {
            _logger.LogError(ex, message);
        }

        public void LogError(string message)
        {
            _logger.LogError(message);
        }

        public void LogWarning(string message)
        {
            _logger.LogWarning(message);
        }
    }
}