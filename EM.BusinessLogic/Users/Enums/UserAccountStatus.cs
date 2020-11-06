using System.ComponentModel;

namespace EM.BusinessLogic.Users.Enums
{
    public enum UserAccountStatus
    {
        [Description("Active")]
        Active,
        [Description("Locked")]
        Locked,
        [Description("Reset")]
        Reset,
        [Description("New")]
        New,
        [Description("Disabled")]
        Disabled
    }
}