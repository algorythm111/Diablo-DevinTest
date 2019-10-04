using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Notifications.Enums
{
    public enum NotificationQueueState
    {
        Queued,
        Delayed,
        Ready,
        Retry,
        Failed,
        Sent,
        Immediate
    }
}
