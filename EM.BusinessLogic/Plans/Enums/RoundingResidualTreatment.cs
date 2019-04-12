using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum RoundingResidualTreatment
    {
        [Description("Ignore")]
        Ignore,
        [Description("Collect")]
        Collect,
        [Description("Pay Out")]
        PayOut,
        [Description("Place in Taxes")]
        PlaceInTaxes
    }
}
