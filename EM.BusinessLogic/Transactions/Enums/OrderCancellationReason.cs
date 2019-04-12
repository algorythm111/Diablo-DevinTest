using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum OrderCancellationReason
    {
        [Description("N/A")]
        None,
        [Description("User Cancelled Order")]
        UserCancelledOrder = 1,
        [Description("Blackout Period")]
        BlackoutPeriod = 2,
        [Description("Grant Expired")]
        GrantExpired = 3,
        [Description("Exercise Not Approved")]
        ExerciseNotApproved = 4,
        [Description("Grant Cancelled by User")]
        GrantCancelledByUser = 5,
        [Description("Vesting Schedule Modified")]
        VestingScheduleModified = 6,
        [Description("Busted Trade")]
        BustedTrade = 7,
        [Description("Grant Deleted")]
        GrantDeleted = 8,
        [Description("Cancelled due to exercise deleted")]
        CancelledDueToExerciseDeleted = 9,
        [Description("Order Expired")]
        OrderExpired = 10,
        [Description("System Error")]
        SystemError = 11,
        [Description("SOA Cancelled Order")]
        SOACancelledOrder = 12,
        [Description("Advisor Cancelled Order")]
        AdvisorCancelledOrder = 13
    }
}
