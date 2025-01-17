using EM.BusinessLogic.Enums;
using Hangfire;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IDocumentManagementMigrationRepository
    {
        [Queue(JobNames.NGQueueId)]
        void MigrateCompanies();
    }
}
