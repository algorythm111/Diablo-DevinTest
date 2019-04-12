using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum EnrollmentElectionType
    {
        [Description("Payroll Change")]
        PayrollChange,
        Refund,
        Withdraw,
        Suspend,
        LumpSum
    }
}
