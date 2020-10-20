using EM.BusinessLogic.Migrations;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Migrations;
using System;
using System.Linq;

namespace EM.Entities.DataAccess
{
    public class MigrationScheduleDal : IMigrationScheduleDal
    {
        public IQueryable<MIG_MIGRATION_SCHEDULE> GetActiveMigrations(MigrationType documentManagement)
        {
            throw new NotImplementedException();
        }
    }
}
