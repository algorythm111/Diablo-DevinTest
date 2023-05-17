using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Migrations
{
    public enum MigrationStatus
    {
        Waiting = 1,
        Processing = 2,
        Completed = 3,
        Error = 4,
        CompletedWithError = 5
    }
}
