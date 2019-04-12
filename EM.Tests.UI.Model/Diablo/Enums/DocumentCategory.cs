using System.ComponentModel;

namespace EM.Tests.UI.Model.Diablo.Enums
{
    public enum DocumentCategory
    {
        [Description("Participant")]
        Participant = 1,

        Plan = 2,

        [Description("Terms & Conditions/Agreement")]
        TermsConditionsAgreement = 3,

        Grant = 4,

        [Description("Vest/Exercise/Release")]
        VestExerciseRelease = 5,

        [Description("Cancellation/Forfeiture/Expiration")]
        CancellationForfeitureExpiration = 6,

        Disposition = 7,

        Accounting = 8,

        Securities = 9,

        Taxation = 10,

        Forms = 11,

        [Description("Education/Training")]
        EducationTraining = 12,

        Miscellaneous = 13,

        Statement = 14,

        FAQ = 15
    }
}
