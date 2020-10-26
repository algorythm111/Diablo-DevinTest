using Certent.EM.AppMonitoring;
using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.Services.Interfaces;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    public class AppMonitoringEventService : IAppMonitoringEventService
    {
        private readonly IEventService<DocumentManagementMigrationEvent> _documentManagementMigrationEventService;
        private readonly IEventService<DocumentManagementDocumentMigrationEvent> _documentManagementDocumentMigrationEventService;
        private readonly BusinessLogicConfigProvider _businessLogicConfigProvider;

        public AppMonitoringEventService(
            IOptions<BusinessLogicConfigProvider> options,
            IEventService<DocumentManagementMigrationEvent> documentManagementMigrationEventService,
            IEventService<DocumentManagementDocumentMigrationEvent> documentManagementDocumentMigrationEventService)
        {
            _documentManagementMigrationEventService = documentManagementMigrationEventService;
            _documentManagementDocumentMigrationEventService = documentManagementDocumentMigrationEventService;
            _businessLogicConfigProvider = options.Value;
        }

        public async Task SubmitDocumentManagementMigrationEvent(DocumentManagementMigrationEvent documentManagementMigrationEvent)
        {
            documentManagementMigrationEvent.Timestamp = DateTimeOffset.Now;
            documentManagementMigrationEvent.MachineName = Environment.MachineName;
            documentManagementMigrationEvent.Environment = _businessLogicConfigProvider.Environment;
            await _documentManagementMigrationEventService.SubmitEvent(documentManagementMigrationEvent).ConfigureAwait(false);
        }

        public async Task SubmitDocumentManagementDocumentMigrationEvent(DocumentManagementDocumentMigrationEvent documentManagementDocumentMigrationEvent)
        {
            documentManagementDocumentMigrationEvent.Timestamp = DateTimeOffset.Now;
            documentManagementDocumentMigrationEvent.MachineName = Environment.MachineName;
            documentManagementDocumentMigrationEvent.Environment = _businessLogicConfigProvider.Environment;
            await _documentManagementDocumentMigrationEventService.SubmitEvent(documentManagementDocumentMigrationEvent).ConfigureAwait(false);
        }
    }
}
