using EM.BusinessLogic.Migrations;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Migrations;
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
        IQueryable<DocumentPackageRecipientLinkGrantPackageCode> GetGrantPackageCodeLinks();
        IQueryable<DOCUMENT_PACKAGE_RELEASE> GetDocumentPackageReleases(decimal companyId);
        IQueryable<EMS_PARTICIPANT_DOCUMENT> GetEmsParticipantDocuments(decimal companyId);
        IQueryable<V_EMS_P_DOC_LINK> GetViewEmsParticipantDocumentLink(decimal companyId);
        IQueryable<EMS_PARTICIPANT_DOCUMENT_CNTR> GetEmsParticipantDocumentCounters(decimal companyId);
        IQueryable<DOCUMENT_PACKAGE> GetDocumentPackages(decimal companyId);
    }
}
