using System.ComponentModel;

namespace EM.BusinessLogic.Enums
{
    public enum ParticipantTaxLocation
    {
        [Description("Residence Address")]
        Residence, // => R
        [Description("Business/Work Address")]
        Business  // => W
    }
}
