using EM.BusinessLogic.Migrations;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Migrations;
using System;
using System.Linq;

namespace EM.Entities.DataAccess
{
    public class MigrationScheduleDal : IMigrationScheduleDal
    {
        private readonly IOracleContext _oracleContext;

        public MigrationScheduleDal(IOracleContext oracleContext)
        {
            _oracleContext = oracleContext;
        }

        public IQueryable<MIG_MIGRATION_SCHEDULE> GetActiveMigrations(MigrationType migrationType)
        {
            return _oracleContext.MIG_MIGRATION_SCHEDULES
                .Where(s => s.MIGMIGRATIONTYPE == migrationType)
                .Where(s => s.MIGSTATUS == MigrationStatus.Waiting || s.MIGSCHEDULETYPE == MigrationScheduleType.Recurring);
        }

        public IQueryable<EMS_PARTICIPANT_DOCUMENT> GetDocumentsForMigration(decimal companyId)
        {
            IQueryable<decimal> filterIds = _oracleContext.DOCUMENT_ENVELOPE_DOCUMENTS.Select(d => d.EMS_PARTICIPANT_DOCUMENT_Signed.DOCID)
                .Concat(_oracleContext.DOCUMENT_ENVELOPE_DOCUMENTS.Select(d => d.EMS_PARTICIPANT_DOCUMENT_Certificate.DOCID))
                .Concat(_oracleContext.DOCUMENT_PACKAGE_DOCUMENTS.Select(d => d.EMS_PARTICIPANT_DOCUMENT.DOCID));

            return _oracleContext.EMS_PARTICIPANT_DOCUMENTS
                .Where(d => d.COMPANYID == companyId)
                .Where(d => d.DELETEDFLAG != "Y")
                .Where(d => d.TYPE != "ESPP")
                .Where(d => !filterIds.Contains(d.DOCID));
        }

        public IQueryable<DOCUMENT_PACKAGE_DOCUMENT> GetMigratedPackageDocuments(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGMIGRATEDDATATYPE == MigratedDataType.DocumentPackageDocument)
                .Where(d => d.DOCMGMT_DOC_DOC.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCMGMT_DOC_DOC);
        }

        public IQueryable<DOCUMENT_ENVELOPE> GetMigratedPackageEnvelopes(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGMIGRATEDDATATYPE == MigratedDataType.DocumentEnvelope)
                .Where(d => d.DOCMGMT_DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCMGMT_DOCUMENT_ENVELOPE);
        }

        public IQueryable<DOCUMENT_PACKAGE> GetMigratedPackages(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGMIGRATEDDATATYPE == MigratedDataType.DocumentPackage)
                .Where(d => d.DOCMGMT_DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCMGMT_DOCUMENT_PACKAGE);
        }
    }
}
