using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPEnrollmentStatus
    {
        Unenrolled,
        Enrolled,
        [Description("Enroll Forward")]
        RollForward
    }
}
