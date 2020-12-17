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
        public int RsAwardPending { get; set; }
        public int StockOptionsPending { get; set; }
        public int GrantPackageCodeId { get; set; }
    }
}
