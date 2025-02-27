using System;
using System.Diagnostics;
using EM.BusinessLogic.BackgroundJobs;
using Microsoft.Extensions.Logging;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Persistence;

namespace EM.Entities.BackgroundJobs
{
    public class NextGenBackgroundJobs : INextGenBackgroundJobs
    {
        private readonly IConnectorRepository _connectorRepository;
        private readonly ILogger<NextGenBackgroundJobs> _logger;

        public NextGenBackgroundJobs(IConnectorRepository connectorRepository, ILogger<NextGenBackgroundJobs> logger)
        {
            _connectorRepository = connectorRepository;
            _logger = logger;
        }

        [Trace]
        public void UpdateQueuedEsppPurchaseRecordsToPendingState()
        {
            try
            {
                _connectorRepository.UpdateQueuedEsppPurchaseRecordsToPendingState();
                _logger.LogInformation("Hangfire: Successfully updated queued ESPP Purchase records");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Hangfire: Unable to update queued ESPP Purchase records");
                throw;
            }
        }
    }
}
