using EM.BusinessLogic.Migrations;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Migrations;
using System.Linq;
using NewRelic.Api.Agent;
using EM.Entities.Views;

namespace EM.Entities.DataAccess
{
    public class MigrationScheduleDal : IMigrationScheduleDal
    {
        private readonly IOracleContext _oracleContext;

        public MigrationScheduleDal(IOracleContext oracleContext)
        {
            _oracleContext = oracleContext;
        }

        [Transaction]
        public IQueryable<MIG_MIGRATION_SCHEDULE> GetActiveMigrations(MigrationType migrationType)
        {
            return _oracleContext.MIG_MIGRATION_SCHEDULES
                .Where(s => s.MIGMIGRATIONTYPE == migrationType)
                .Where(s => s.MIGSTATUS == MigrationStatus.Waiting || s.MIGSCHEDULETYPE == MigrationScheduleType.Recurring);
        }

        [Transaction]
        public IQueryable<DOCUMENT_PACKAGE_RELEASE> GetDocumentPackageReleases(decimal companyId)
        {
            return _oracleContext.DOCUMENT_PACKAGE_RELEASES.Where(x => x.COMPANYID == companyId);
        }

        [Transaction]
        public IQueryable<DOCUMENT_PACKAGE> GetDocumentPackages(decimal companyId)
        {
            return _oracleContext.DOCUMENT_PACKAGES.Where(x => x.COMPANYID == companyId);
        }

        [Transaction]
        public IQueryable<EMS_PARTICIPANT_DOCUMENT> GetDocumentsForMigration(decimal companyId)
        {
            IQueryable<decimal?> filterIds = _oracleContext.DOCUMENT_ENVELOPE_DOCUMENTS.Select(d => d.SIGNEDDOCID)
                           .Concat(_oracleContext.DOCUMENT_ENVELOPE_DOCUMENTS.Select(d => (decimal?)d.DOCID))
                           .Concat(_oracleContext.DOCUMENT_ENVELOPE_DOCUMENTS.Select(d => (decimal?)d.CERTIFICATEDOCID))
                           .Concat(_oracleContext.DOCUMENT_PACKAGE_DOCUMENTS.Select(d => (decimal?)d.DOCID))
                           .Distinct();

            return _oracleContext.EMS_PARTICIPANT_DOCUMENTS
                .Where(d => d.COMPANYID == companyId)
                .Where(d => d.DELETEDFLAG != "Y")
                .Where(d => d.TYPE != "ESPP")
                .Where(d => !filterIds.Contains(d.DOCID));
        }

        [Transaction]
        public IQueryable<EMS_PARTICIPANT_DOCUMENT_CNTR> GetEmsParticipantDocumentCounters(decimal companyId)
        {
            return _oracleContext.EMS_PARTICIPANT_DOCUMENT_CNTR.Where(x => x.COMPANYID == companyId);
        }

        [Transaction]
        public IQueryable<EMS_PARTICIPANT_DOCUMENT> GetEmsParticipantDocuments(decimal companyId)
        {
            return _oracleContext.EMS_PARTICIPANT_DOCUMENTS.Where(x => x.COMPANYID == companyId);
        }

        [Transaction]
        public IQueryable<DocumentPackageRecipientLinkGrantPackageCode> GetGrantPackageCodeLinks()
        {
            return _oracleContext.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkGrantPackageCode>();
        }

        [Transaction]
        public IQueryable<DOCUMENT_PACKAGE_DOCUMENT> GetMigratedPackageDocuments(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGMIGRATEDDATATYPE == MigratedDataType.DocumentPackageDocument)
                .Where(d => d.DOCMGMT_DOC_DOC.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCMGMT_DOC_DOC);
        }

        [Transaction]
        public IQueryable<DOCUMENT_ENVELOPE> GetMigratedPackageEnvelopes(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGMIGRATEDDATATYPE == MigratedDataType.DocumentEnvelope)
                .Where(d => d.DOCMGMT_DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCMGMT_DOCUMENT_ENVELOPE);
        }

        [Transaction]
        public IQueryable<DOCUMENT_PACKAGE> GetMigratedPackages(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGMIGRATEDDATATYPE == MigratedDataType.DocumentPackage)
                .Where(d => d.DOCMGMT_DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCMGMT_DOCUMENT_PACKAGE);
        }

        [Transaction]
        public IQueryable<V_EMS_P_DOC_LINK> GetViewEmsParticipantDocumentLink(decimal companyId)
        {
            return _oracleContext.V_EMS_P_DOC_LINK.Where(x => x.COMPANYID == companyId);
        }
    }
}
