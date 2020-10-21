using EM.BusinessLogic.Migrations;
using EM.Entities.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Migrations
{
    public class MIG_MIGRATION_SCHEDULE
    {
        public decimal MIGMIGRATIONSCHEDULEID { get; set; }
        public decimal COMPANYID { get; set; }
        public string MIGRATIONDATA { get; set; }
        public MigrationType MIGMIGRATIONTYPE { get; set; }
        public MigrationScheduleType MIGSCHEDULETYPE { get; set; }
        public MigrationStatus MIGSTATUS { get; set; }
        public DateTimeOffset MIGSTATUSDATETIME { get; set; }

        public BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public ICollection<MIG_MIGRATED_DATA> MIG_MIGRATED_DATAS { get; set; }
    }
}
