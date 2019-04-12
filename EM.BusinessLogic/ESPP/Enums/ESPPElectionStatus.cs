using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPElectionStatus
    {
        [Description("Election Changes")]
        None,
        [Description("Withdraw from Offering Period")]
        WithdrawFromOfferingPeriod,
        [Description("Suspend Payroll Contributions")]
        SuspendPayrollContributions
    }
}
