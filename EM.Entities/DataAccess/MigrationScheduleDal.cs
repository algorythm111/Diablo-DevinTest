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
            return _oracleContext.EMS_PARTICIPANT_DOCUMENTS
                .Where(d => d.COMPANYID == companyId);
        }

        public IQueryable<DOCUMENT_PACKAGE_DOCUMENT> GetMigratedPackageDocuments(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGMIGRATEDDATATYPE == MigratedDataType.DocumentPackageDocument)
                .Where(d => d.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCUMENT_PACKAGE_DOCUMENT);
        }

        public IQueryable<DOCUMENT_ENVELOPE> GetMigratedPackageEnvelopes(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGMIGRATEDDATATYPE == MigratedDataType.DocumentEnvelope)
                .Where(d => d.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCUMENT_ENVELOPE);
        }

        public IQueryable<DOCUMENT_PACKAGE> GetMigratedPackages(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGMIGRATEDDATATYPE == MigratedDataType.DocumentPackage)
                .Where(d => d.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCUMENT_PACKAGE);
        }
    }
}
