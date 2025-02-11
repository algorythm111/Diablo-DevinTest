using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Enum
{
    public enum CancellationReason
    {
        Termination,
        Performance,
        Expiration,
        Modification,
        Cancellation,
        Transfer
    }
    public enum ExpenseTreatment
    {
        Accelerate,
        Reverse
    }
}
