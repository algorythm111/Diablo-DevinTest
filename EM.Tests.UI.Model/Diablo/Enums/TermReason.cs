using EM.BusinessLogic.Plans.Enums;
using System.ComponentModel;

namespace EM.Tests.UI.Model.Diablo.Enums
{
    // Could use EM.BusinessLogic.Plans.Enums.TerminationType enum, but it is missing descriptions
    public enum TermReason
    {
        [Description("Termination for Cause")]
        ForCause,

        [Description("Voluntary Termination")]
        Voluntary,

        [Description("Involuntary Termination")]
        Involuntary,

        [Description("Termination Due to Death")]
        DueToDeath,

        [Description("Termination Due to Disability")]
        DueToDisability,

        [Description("Termination Due to Retirement")]
        DueToRetirement,
    }

    public static class TermReasonExtensions
    {
        public static TermReason ToTermReason(this TerminationType value)
        {
            switch (value)
            {
                case TerminationType.ForCause:
                    return TermReason.ForCause;
                case TerminationType.Voluntary:
                    return TermReason.Voluntary;
                case TerminationType.Involuntary:
                    return TermReason.Involuntary;
                case TerminationType.Death:
                    return TermReason.DueToDeath;
                case TerminationType.Disability:
                    return TermReason.DueToDisability;
                case TerminationType.Retirement:
                    return TermReason.DueToRetirement;
                default:
                    return default(TermReason);
            }
        }

        public static TerminationType ToTerminationType(this TermReason value)
        {
            switch (value)
            {
                case TermReason.ForCause:
                    return TerminationType.ForCause;
                case TermReason.Voluntary:
                    return TerminationType.Voluntary;
                case TermReason.Involuntary:
                    return TerminationType.Involuntary;
                case TermReason.DueToDeath:
                    return TerminationType.Death;
                case TermReason.DueToDisability:
                    return TerminationType.Disability;
                case TermReason.DueToRetirement:
                    return TerminationType.Retirement;
                default:
                    return default(TerminationType);
            }
        }
    }
}
