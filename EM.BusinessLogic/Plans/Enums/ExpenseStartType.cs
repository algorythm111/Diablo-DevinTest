using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum ExpenseStartType
    {
        [Description("Grant Date")]
        GrantDate,
        [Description("Vesting Start Date")]
        VestingStartDate
    }
}
