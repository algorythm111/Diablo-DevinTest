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
                .Where(s => s.MIGRATIONTYPE == migrationType)
                .Where(s => s.MIGRATIONSTATUS == MigrationStatus.Waiting || s.MIGRATIONSCHEDULETYPE == MigrationScheduleType.Recurring);
        }

        public IQueryable<EMS_PARTICIPANT_DOCUMENT> GetDocumentsForMigration(decimal companyId)
        {
            throw new NotImplementedException();
        }

        public IQueryable<DOCUMENT_PACKAGE_DOCUMENT> GetMigratedPackageDocuments(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGRATIONDATATYPE == MigratedDataType.DocumentPackageDocument)
                .Where(d => d.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCUMENT_PACKAGE_DOCUMENT);
        }

        public IQueryable<DOCUMENT_ENVELOPE> GetMigratedPackageEnvelopes(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGRATIONDATATYPE == MigratedDataType.DocumentEnvelope)
                .Where(d => d.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCUMENT_ENVELOPE);
        }

        public IQueryable<DOCUMENT_PACKAGE> GetMigratedPackages(decimal companyId)
        {
            return _oracleContext.MIG_MIGRATED_DATAS
                .Where(d => d.MIGRATIONDATATYPE == MigratedDataType.DocumentPackage)
                .Where(d => d.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(d => d.DOCUMENT_PACKAGE);
        }
    }
}
