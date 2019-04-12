using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum GrantActionSetup
    {
        None,
        Acknowledgement,
        [Description("Acceptance Requested")]
        AcceptanceRequested,
        [Description("Acceptance Required")]
        AcceptanceRequired,
        [Description("Acceptance Enforced")]
        AcceptanceEnforced
    }
}
