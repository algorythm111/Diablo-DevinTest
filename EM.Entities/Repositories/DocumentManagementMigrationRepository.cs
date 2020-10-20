using Certent.EM.Logging;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Migrations;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Migrations;
using log4net.Core;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class DocumentManagementMigrationRepository : IDocumentManagementMigrationRepository
    {
        private readonly ILogger<DocumentManagementMigrationRepository> _logger;
        private readonly IMigrationScheduleDal _migrationScheduleDal;
        private readonly IOracleContext _oracleContext;

        public DocumentManagementMigrationRepository(
            ILogger<DocumentManagementMigrationRepository> logger,
            IMigrationScheduleDal migrationScheduleDal,
            IOracleContext oracleContext)
        {
            _logger = logger;
            _migrationScheduleDal = migrationScheduleDal;
            _oracleContext = oracleContext;
        }

        public void MigrateCompanies()
        {
            _logger.LogDebug($"Processing {nameof(this.MigrateCompanies)}");

            // Get list of potential migrations to process
            List<MIG_MIGRATION_SCHEDULE> activeMigrations = _migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                .AsNoTracking()
                .ToList();
            _logger.LogInformation("Processing {migrationCount} migrations.", activeMigrations.Count);

            foreach (MIG_MIGRATION_SCHEDULE migration in activeMigrations)
            {
                using (_logger.CreateContext(b => b.WithProperty("MigrationId", migration.MIGMIGRATIONSCHEDULEID)))
                {
                    _logger.LogInformation("Reviewing migration.");
                    // Reget migration as it might have changed during processing (only possible in multi-server scenario)
                    MIG_MIGRATION_SCHEDULE currentMigration = _migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                        .AsNoTracking()
                        .FirstOrDefault(m => m.MIGMIGRATIONSCHEDULEID == migration.MIGMIGRATIONSCHEDULEID);

                    // If no longer active, continue on to next
                    if (currentMigration == null)
                    {
                        _logger.LogInformation("Migration already processed.");
                        continue;
                    }

                    _logger.LogInformation("Locking migration.");
                    currentMigration.MIGRATIONSTATUS = MigrationStatus.Processing;
                    _oracleContext.SaveChanges();

                    this.ProcessMigration(currentMigration);
                }
            }
        }

        private void ProcessMigration(MIG_MIGRATION_SCHEDULE migration)
        {
            _logger.LogInformation("Processing migration");
        }
    }
}
