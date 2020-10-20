using Certent.EM.AppMonitoring;
using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.Services.Interfaces;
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

        public AppMonitoringEventService(IEventService<DocumentManagementMigrationEvent> documentManagementMigrationEventService)
        {
            _documentManagementMigrationEventService = documentManagementMigrationEventService;
        }

        public void SubmitDocumentManagementMigrationEvent(DocumentManagementMigrationEvent documentManagementMigrationEvent)
        {
            documentManagementMigrationEvent.Timestamp = DateTimeOffset.Now;
            _documentManagementMigrationEventService.SubmitEvent(documentManagementMigrationEvent);
        }
    }
}
