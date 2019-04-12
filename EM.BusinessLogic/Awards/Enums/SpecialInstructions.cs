using System.ComponentModel;

namespace EM.BusinessLogic.Awards.Enums
{
    public enum SpecialInstructions
    {
        None = 0,
        Bypass = 1,
        [Description("No Reporting")]
        NoReporting = 2,
        [Description("Special Process")]
        SpecialProcess = 3
    }
}