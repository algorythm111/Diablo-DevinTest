using EM.BusinessLogic.Migrations;
using EM.Entities.Awards;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Migrations;
using EM.Entities.Plans;
using EM.Entities.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface IMigrationScheduleDal
    {
        IQueryable<MIG_MIGRATION_SCHEDULE> GetActiveMigrations(MigrationType migrationType);
        IQueryable<EMS_PARTICIPANT_DOCUMENT> GetDocumentsForMigration(decimal companyId);
        IQueryable<DOCUMENT_PACKAGE> GetMigratedPackages(decimal companyId);
        IQueryable<DOCUMENT_PACKAGE_DOCUMENT> GetMigratedPackageDocuments(decimal companyId);
        IQueryable<DOCUMENT_ENVELOPE> GetMigratedPackageEnvelopes(decimal companyId);
        IQueryable<BS__EMS_STOCK_OPTION_PLAN> GetStockOptionPlans(decimal companyId);
        IQueryable<EMS_GRANT_DOCUMENT> GetGrantDocuments(decimal companyId);
        IQueryable<BS__EMS_STOCK_OPTION_EXERCISE> GetStockOptionExercises(decimal companyId);
        IQueryable<DocumentPackageRecipientLinkGrantPackageCode> GetGrantPackageCodeLinks();
        IQueryable<DOCUMENT_PACKAGE_RELEASE> GetDocumentPackageReleases(decimal companyId);
        IQueryable<EMS_PARTICIPANT_DOCUMENT> GetEmsParticipantDocuments(decimal companyId);
        IQueryable<V_EMS_P_DOC_LINK> GetViewEmsParticipantDocumentLink(decimal companyId);
        IQueryable<EMS_PARTICIPANT_DOCUMENT_CNTR> GetEmsParticipantDocumentCounters(decimal companyId);
        IQueryable<DOCUMENT_PACKAGE> GetDocumentPackages(decimal companyId);
    }
}
