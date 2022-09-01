using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum GrantActionSetup
    {
        None = 0,
        Acknowledgement = 1,
        [Description("Acceptance Requested")]
        AcceptanceRequested = 2,
        [Description("Acceptance Required")]
        AcceptanceRequired = 3
    }
}
