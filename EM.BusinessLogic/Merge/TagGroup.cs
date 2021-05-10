using System.ComponentModel;

namespace EM.BusinessLogic.Merge
{
    public enum TagGroup
    {
        [Description("Grant")]
        Award,

        [Description("Document Management")]
        DocumentManagement,

        [Description("Company")]
        Company,

        [Description("Participant")]
        EquityHolder,

        [Description("Miscellaneous")]
        Miscellaneous,

        [Description("Stock Option Exercise")]
        OptionExercise,

        [Description("Partner")]
        Partner,

        [Description("Seed Capital")]
        SeedCapital,

        [Description("Security Transaction")]
        SecurityTransaction,
    }
}
