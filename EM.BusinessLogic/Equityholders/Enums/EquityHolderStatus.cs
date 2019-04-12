using System.ComponentModel;

namespace EM.BusinessLogic.Equityholders.Enums
{
    public enum EquityHolderStatus
    {
        Active,
        [Description("Leave of Absence")]
        LeaveOfAbsence,
        Terminated,
        Transferred
    }
}
