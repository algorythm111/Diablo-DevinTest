using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.AppMonitoring
{
    public class DocumentManagementGrantAccepantancePackageMigrationEvent : DocumentManagementMigrationEvent
    {
        public override DiabloEventCategory DiabloEventCategory { get; } = DiabloEventCategory.DocumentManagementGrantAcceptancePackageMigration;
        public int PendingRsAwards { get; set; }
        public int PendingStockOptions { get; set; }
        public int GrantPackageCodeId { get; set; }
    }
}
