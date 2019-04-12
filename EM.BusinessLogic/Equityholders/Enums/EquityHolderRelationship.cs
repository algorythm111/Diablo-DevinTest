using System.ComponentModel;

namespace EM.BusinessLogic.Equityholders.Enums
{
    public enum EquityHolderRelationship
    {
        Employee,
        [Description("Non-Employee")]
        NonEmployee,
        Shareholder,
        Unknown
    }
}
