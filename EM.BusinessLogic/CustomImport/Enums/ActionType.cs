using System.ComponentModel;

namespace EM.BusinessLogic.CustomImport.Enums
{
    public enum ActionType
    {
        [Description("A")]
        ImportIfNoErrors,
        [Description("S")]
        ImportSkipErrors,
        [Description("V")]
        Validate
    }
}
