using EM.BusinessLogic.Migrations;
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
    }
}
