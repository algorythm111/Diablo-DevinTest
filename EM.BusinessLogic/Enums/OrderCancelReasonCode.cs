using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Enums
{
    public enum OrderCancelReasonCode
    {
        OrderCancelledByUser = 1,
        BlackoutPeriod = 2,
        GrantExpiration = 3,
        ExerciseDisapproval = 4,
        GrantCancelledByUser = 5,
        VestingScheduleModification = 6,
        OrderBusted = 7,
        GrantDeleted = 8,
        ExerciseDeleted = 9,
        LimitExpired = 10,
        SystemError = 11,
        OrderCancelledBySOA = 12,
        OrderCancelledByAdvisor = 13
    }
}
