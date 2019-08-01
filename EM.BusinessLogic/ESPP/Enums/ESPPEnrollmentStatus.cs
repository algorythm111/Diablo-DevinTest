using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPEnrollmentStatus
    {
        Unenrolled,
        Enrolled,
        [Description("Enroll Forward")]
        RollForward,
        [Description("Withdraw, Refund")]
        Withdraw_Refund,
        Suspend,
        [Description("Suspend, Refund")]
        Suspend_Refund,
        Withdraw,
        [Description("Suspend, Withdraw, Refund")]
        Suspend_Withdraw_Refund
    }
}
