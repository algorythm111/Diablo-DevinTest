using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Notifications
{
    public enum NotificationQueueEventType
    {
        Blocked = 1,
        Bounce,
        Deferred,
        Delivered,
        Dropped,
        Processed,
    }

    public class NOTIFICATION_QUEUE_EVENT
    {
        public decimal NOTIFICATIONQUEUEEVENTID { get; set; }
        public decimal NOTIFICATIONQUEUEID { get; set; }
        public string EVENTJSON { get; set; }
        public string EMAIL { get; set; }
        public string EVENTSTRING { get; set; }
        public DateTimeOffset EVENTTIMESTAMP { get; set; }
        public NotificationQueueEventType? NotificationQueueEventType { get; set; }
        public DateTimeOffset TIMESTAMP { get; set; }

        // Navigation Properties
        public NOTIFICATION_QUEUE NOTIFICATION_QUEUE { get; set; }
    }
}
