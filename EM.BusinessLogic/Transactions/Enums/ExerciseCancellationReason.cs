using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum ExerciseCancellationReason
    {
        [Description("Not Cancelled")]
        NotCancelled,
        [Description("User Cancelled Order")]
        UserCancelledOrder,
        [Description("Blackout Period")]
        BlackoutPeriod,
        [Description("Grant Expired")]
        GrantExpired,
        [Description("Exercise Not Approved")]
        ExerciseNotApproved,
        [Description("Grant Cancelled by User")]
        GrantCancelledByUser,
        [Description("Vesting Schedule Modified")]
        VestingScheduleModified,
        [Description("Busted Trade")]
        BustedTrade,
        [Description("Grant Deleted")]
        GrantDeleted,
        [Description("Cancelled due to exercise deleted")]
        CancelledDueToExerciseDeleted,
        [Description("Order Expired")]
        OrderExpired,
        [Description("System Error")]
        SystemError,
        [Description("SOA Cancelled Order")]
        SOACancelledOrder,
        [Description("Advisor Cancelled Order")]
        AdvisorCancelledOrder
    }
}
