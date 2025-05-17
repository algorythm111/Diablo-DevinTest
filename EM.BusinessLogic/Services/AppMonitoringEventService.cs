using Certent.EM.AppMonitoring;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    public class AppMonitoringEventService : IAppMonitoringEventService
    {
        private readonly IAppMonitoringEventService<DocumentManagementCompanyDataMigrationEvent> _documentManagementCompanyDataMigrationEventService;
        private readonly IAppMonitoringEventService<DocumentManagementDocumentMigrationEvent> _documentManagementDocumentMigrationEventService;
        private readonly IAppMonitoringEventService<DocumentManagementMigrationEvent> _documentManagementMigrationEventService;
        private readonly IAppMonitoringEventService<DocumentManagementAutoDeletePackageRecipientLinkEvent> _documentManagementAutoDeletePackageRecipientLinkEventService;

        public AppMonitoringEventService(
            IAppMonitoringEventService<DocumentManagementCompanyDataMigrationEvent> documentManagementCompanyDataMigrationEventService,
            IAppMonitoringEventService<DocumentManagementDocumentMigrationEvent> documentManagementDocumentMigrationEventService,
            IAppMonitoringEventService<DocumentManagementMigrationEvent> documentManagementMigrationEventService,
            IAppMonitoringEventService<DocumentManagementAutoDeletePackageRecipientLinkEvent> documentManagementAutoDeletePackageRecipientLinkEventService)
        {
            _documentManagementCompanyDataMigrationEventService = documentManagementCompanyDataMigrationEventService;
            _documentManagementDocumentMigrationEventService = documentManagementDocumentMigrationEventService;
            _documentManagementMigrationEventService = documentManagementMigrationEventService;
            _documentManagementAutoDeletePackageRecipientLinkEventService = documentManagementAutoDeletePackageRecipientLinkEventService;
        }

        [Trace]
        public async Task SubmitDocumentManagementMigrationEvent(DocumentManagementCompanyDataMigrationEvent documentManagementMigrationEvent)
        {
            documentManagementMigrationEvent.Timestamp = DateTimeOffset.Now;
            await _documentManagementCompanyDataMigrationEventService.SubmitEventAsync(documentManagementMigrationEvent).ConfigureAwait(false);
        }

        [Trace]
        public async Task SubmitDocumentManagementDocumentMigrationEvent(DocumentManagementDocumentMigrationEvent documentManagementDocumentMigrationEvent)
        {
            documentManagementDocumentMigrationEvent.Timestamp = DateTimeOffset.Now;
            await _documentManagementDocumentMigrationEventService.SubmitEventAsync(documentManagementDocumentMigrationEvent).ConfigureAwait(false);
        }

        [Trace]
        public async Task SubmitDocumentManagementMigrationEvent(DocumentManagementMigrationEvent @event)
        {
            @event.Timestamp = DateTimeOffset.Now;
            await _documentManagementMigrationEventService.SubmitEventAsync(@event).ConfigureAwait(false);
        }

        [Trace]
        public async Task SubmitEvent(DocumentManagementAutoDeletePackageRecipientLinkEvent @event)
        {
            @event.Timestamp = DateTimeOffset.Now;
            await _documentManagementAutoDeletePackageRecipientLinkEventService.SubmitEventAsync(@event).ConfigureAwait(false);
        }
    }
}
