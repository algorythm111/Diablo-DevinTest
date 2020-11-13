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

        public AppMonitoringEventService(
            IEventService<DocumentManagementMigrationEvent> documentManagementMigrationEventService,
            IEventService<DocumentManagementDocumentMigrationEvent> documentManagementDocumentMigrationEventService)
        {
            _documentManagementMigrationEventService = documentManagementMigrationEventService;
            _documentManagementDocumentMigrationEventService = documentManagementDocumentMigrationEventService;
        }

        public async Task SubmitDocumentManagementMigrationEvent(DocumentManagementMigrationEvent documentManagementMigrationEvent)
        {
            documentManagementMigrationEvent.Timestamp = DateTimeOffset.Now;
            await _documentManagementMigrationEventService.SubmitEvent(documentManagementMigrationEvent).ConfigureAwait(false);
        }

        public async Task SubmitDocumentManagementDocumentMigrationEvent(DocumentManagementDocumentMigrationEvent documentManagementDocumentMigrationEvent)
        {
            documentManagementDocumentMigrationEvent.Timestamp = DateTimeOffset.Now;
            await _documentManagementDocumentMigrationEventService.SubmitEvent(documentManagementDocumentMigrationEvent).ConfigureAwait(false);
        }
    }
}
