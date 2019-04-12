using System.ComponentModel;

namespace EM.BusinessLogic.Reports.Enums
{
    public enum FtpFlag
    {
        [Description("Yes")]
        Y,
        [Description("Completed")]
        C,
        [Description("No")]
        N,
        [Description("Failed")]
        F,
    }
}
