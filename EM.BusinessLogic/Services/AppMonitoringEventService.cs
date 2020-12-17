using Certent.EM.AppMonitoring;
using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.Services.Interfaces;
using System;
using System.Threading.Tasks;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Services
{
    public class AppMonitoringEventService : IAppMonitoringEventService
    {
        private readonly IEventService<DocumentManagementCompanyDataMigrationEvent> _documentManagementCompanyDataMigrationEventService;
        private readonly IEventService<DocumentManagementDocumentMigrationEvent> _documentManagementDocumentMigrationEventService;
        private readonly IEventService<DocumentManagementMigrationEvent> _documentManagementMigrationEventService;

        public AppMonitoringEventService(
            IEventService<DocumentManagementCompanyDataMigrationEvent> documentManagementCompanyDataMigrationEventService,
            IEventService<DocumentManagementDocumentMigrationEvent> documentManagementDocumentMigrationEventService,
            IEventService<DocumentManagementMigrationEvent> documentManagementMigrationEventService)
        {
            _documentManagementCompanyDataMigrationEventService = documentManagementCompanyDataMigrationEventService;
            _documentManagementDocumentMigrationEventService = documentManagementDocumentMigrationEventService;
            _documentManagementMigrationEventService = documentManagementMigrationEventService;
        }

        [Transaction]
        public async Task SubmitDocumentManagementMigrationEvent(DocumentManagementCompanyDataMigrationEvent documentManagementMigrationEvent)
        {
            documentManagementMigrationEvent.Timestamp = DateTimeOffset.Now;
            await _documentManagementCompanyDataMigrationEventService.SubmitEvent(documentManagementMigrationEvent).ConfigureAwait(false);
        }

        [Transaction]
        public async Task SubmitDocumentManagementDocumentMigrationEvent(DocumentManagementDocumentMigrationEvent documentManagementDocumentMigrationEvent)
        {
            documentManagementDocumentMigrationEvent.Timestamp = DateTimeOffset.Now;
            await _documentManagementDocumentMigrationEventService.SubmitEvent(documentManagementDocumentMigrationEvent).ConfigureAwait(false);
        }

        [Transaction]
        public async Task SubmitDocumentManagementMigrationEvent(DocumentManagementMigrationEvent @event)
        {
            @event.Timestamp = DateTimeOffset.Now;
            await _documentManagementMigrationEventService.SubmitEvent(@event).ConfigureAwait(false);
        }
    }
}
