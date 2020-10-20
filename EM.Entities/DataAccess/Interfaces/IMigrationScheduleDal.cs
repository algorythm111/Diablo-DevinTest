using EM.BusinessLogic.Migrations;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface IMigrationScheduleDal
    {
        IQueryable<MIG_MIGRATION_SCHEDULE> GetActiveMigrations(MigrationType documentManagement);
        IQueryable<EMS_PARTICIPANT_DOCUMENT> GetDocumentsForMigration(decimal cOMPANYID);
        IQueryable<DOCUMENT_PACKAGE> GetMigratedPackages(decimal companyId);
        IQueryable<DOCUMENT_PACKAGE_DOCUMENT> GetMigratedPackageDocuments(decimal companyId);
        IQueryable<DOCUMENT_ENVELOPE> GetMigratedPackageEnvelopes(decimal companyId);
    }
}
