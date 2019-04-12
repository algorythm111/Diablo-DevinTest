using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPEmployeeTransactionType
    {
        [Description("Employee Contribution")]
        EmployeeContribution,
        [Description("Employer Contribution")]
        EmployerContribution,
        Purchase,
        Refund,
        [Description("Limit Refund")]
        LimitRefund,
        [Description("Fractional Refund")]
        FractionalRefund,
        [Description("Balance Debit")]
        BalanceDebit,
        [Description("Carry Forward")]
        CarryForward,
        [Description("Initial Balance Forward")]
        InitialBalanceForward,
        [Description("Share Fraction Residual")]
        ShareFractionResidual,
        [Description("Share Limit Residual")]
        ShareLimitResidual
    }
}
