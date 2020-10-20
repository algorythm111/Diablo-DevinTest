using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.DataAccess.Interfaces;
using log4net.Core;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class DocumentManagementMigrationRepository : IDocumentManagementMigrationRepository
    {
        private readonly ILogger<DocumentManagementMigrationRepository> _logger;
        private readonly IMigrationScheduleDal _migrationScheduleDal;

        public DocumentManagementMigrationRepository(
            ILogger<DocumentManagementMigrationRepository> logger,
            IMigrationScheduleDal migrationScheduleDal)
        {
            _logger = logger;
            _migrationScheduleDal = migrationScheduleDal;
        }

        public void MigrateCompanies()
        {

        }
    }
}
