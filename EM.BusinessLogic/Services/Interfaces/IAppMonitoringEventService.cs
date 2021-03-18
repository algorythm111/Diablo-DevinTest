using EM.BusinessLogic.AppMonitoring;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Interfaces
{
    public interface IAppMonitoringEventService
    {
        Task SubmitDocumentManagementMigrationEvent(DocumentManagementCompanyDataMigrationEvent documentManagementMigrationEvent);
        Task SubmitDocumentManagementDocumentMigrationEvent(DocumentManagementDocumentMigrationEvent documentManagementDocumentMigrationEvent);
        Task SubmitDocumentManagementMigrationEvent(DocumentManagementMigrationEvent @event);
        Task SubmitEvent(DocumentManagementAutoDeletePackageRecipientLinkEvent @event);
    }
}
