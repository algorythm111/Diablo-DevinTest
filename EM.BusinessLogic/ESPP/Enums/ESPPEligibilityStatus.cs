using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPEligibilityStatus
    {
        [Description("1 - Eligible to enroll in OP")]
        EligibleToEnroll = 1,
        [Description("2 - Not Eligible to enroll in OP")]
        NotEligibleToEnroll = 2,
        [Description("3 - Eligible to enroll & make Distrib. Elections")]
        EligbleToEnrollAndMakeElections = 3
    }
}
