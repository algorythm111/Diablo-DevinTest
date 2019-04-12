using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum TerminationType
    {
        [Description("For Cause")]
        ForCause = 1,
        Voluntary = 2,
        Involuntary = 3,
        Death = 4,
        Disability = 5,
        Retirement = 459
    }
}
