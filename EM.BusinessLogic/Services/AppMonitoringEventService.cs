using Certent.EM.AppMonitoring;
using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.Services.Interfaces;
using NewRelic.Api.Agent;
using System;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    public class AppMonitoringEventService : IAppMonitoringEventService
    {
        private readonly IEventService<DocumentManagementCompanyDataMigrationEvent> _documentManagementCompanyDataMigrationEventService;
        private readonly IEventService<DocumentManagementDocumentMigrationEvent> _documentManagementDocumentMigrationEventService;
        private readonly IEventService<DocumentManagementMigrationEvent> _documentManagementMigrationEventService;
        private readonly IEventService<DocumentManagementAutoDeletePackageRecipientLinkEvent> _documentManagementAutoDeletePackageRecipientLinkEventService;

        public AppMonitoringEventService(
            IEventService<DocumentManagementCompanyDataMigrationEvent> documentManagementCompanyDataMigrationEventService,
            IEventService<DocumentManagementDocumentMigrationEvent> documentManagementDocumentMigrationEventService,
            IEventService<DocumentManagementMigrationEvent> documentManagementMigrationEventService,
            IEventService<DocumentManagementAutoDeletePackageRecipientLinkEvent> documentManagementAutoDeletePackageRecipientLinkEventService)
        {
            _documentManagementCompanyDataMigrationEventService = documentManagementCompanyDataMigrationEventService;
            _documentManagementDocumentMigrationEventService = documentManagementDocumentMigrationEventService;
            _documentManagementMigrationEventService = documentManagementMigrationEventService;
            _documentManagementAutoDeletePackageRecipientLinkEventService = documentManagementAutoDeletePackageRecipientLinkEventService;
        }

        [Transaction]
        public async Task SubmitDocumentManagementMigrationEvent(DocumentManagementCompanyDataMigrationEvent documentManagementMigrationEvent)
        {
            documentManagementMigrationEvent.Timestamp = DateTimeOffset.Now;
            await _documentManagementCompanyDataMigrationEventService.SubmitEventAsync(documentManagementMigrationEvent).ConfigureAwait(false);
        }

        [Transaction]
        public async Task SubmitDocumentManagementDocumentMigrationEvent(DocumentManagementDocumentMigrationEvent documentManagementDocumentMigrationEvent)
        {
            documentManagementDocumentMigrationEvent.Timestamp = DateTimeOffset.Now;
            await _documentManagementDocumentMigrationEventService.SubmitEventAsync(documentManagementDocumentMigrationEvent).ConfigureAwait(false);
        }

        [Transaction]
        public async Task SubmitDocumentManagementMigrationEvent(DocumentManagementMigrationEvent @event)
        {
            @event.Timestamp = DateTimeOffset.Now;
            await _documentManagementMigrationEventService.SubmitEventAsync(@event).ConfigureAwait(false);
        }

        [Transaction]
        public async Task SubmitEvent(DocumentManagementAutoDeletePackageRecipientLinkEvent @event)
        {
            @event.Timestamp = DateTimeOffset.Now;
            await _documentManagementAutoDeletePackageRecipientLinkEventService.SubmitEventAsync(@event).ConfigureAwait(false);
        }
    }
}
