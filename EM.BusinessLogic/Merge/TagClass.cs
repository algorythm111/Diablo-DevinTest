using System.ComponentModel;

namespace EM.BusinessLogic.Merge
{
    public enum TagClass
    {
        [Description("Grant")]
        Award,

        [Description("Document Package")]
        DocumentPackage,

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
