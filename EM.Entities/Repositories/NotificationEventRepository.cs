using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace EM.Entities.Repositories
{
    public class NotificationEventRepository : INotificationEventRepository
    {
        private readonly IOracleContext _oracleContext;
        private readonly INotificationDal _notificationDal;
        private readonly ILogger<NotificationEventRepository> _logger;

        public NotificationEventRepository(IOracleContext oracleContext, INotificationDal notificationDal, ILogger<NotificationEventRepository> logger)
        {
            _oracleContext = oracleContext;
            _notificationDal = notificationDal;
            _logger = logger;
        }

        public void HandleNotificationWebhook(INotificationWebHookBodyReader bodyReader)
        {
            foreach (INotificationWebHookEventReader @event in bodyReader.GetNotificationWebHookEventReaders())
            {
                NotificationWebhookEventType? eventType = @event.GetEventType();

                NOTIFICATION_QUEUE record = _notificationDal.GetNotificationQueueByNotificationId(@event.GetNotificationId())
                    .Single();
                
                _logger.LogDebug("Notification webhook event: NotificationQueueId: {NotificationQueueId}, NotificationId: {NotificationId}, EventType: {EventType}", 
                    record.QUEUEID, record.NOTIFICATIONID, eventType);

                record.NOTIFICATION_QUEUE_EVENTS.Add(new Notifications.NOTIFICATION_QUEUE_EVENT()
                {
                    EMAIL = @event.GetEmail(),
                    EVENTJSON = @event.GetRaw(),
                    EVENTTIMESTAMP = @event.GetEventTimestamp(),
                    EVENTSTRING = @event.GetRawEventType(),
                    NOTIFICATIONQUEUEEVENTID = _oracleContext.GetSequence("seq_notification_queue_event").GetNextVal(),
                    NotificationQueueEventType = GetNotificationQueueEventType(eventType),
                    NOTIFICATIONQUEUEID = record.QUEUEID,
                    NOTIFICATION_QUEUE = record,
                    TIMESTAMP = DateTimeOffset.Now,
                });
            }

            _oracleContext.SaveChanges();

            NotificationQueueEventType? GetNotificationQueueEventType(NotificationWebhookEventType? notificationWebhookEventType)
            {
                switch (notificationWebhookEventType)
                {
                    case NotificationWebhookEventType.Blocked: return NotificationQueueEventType.Blocked;
                    case NotificationWebhookEventType.Bounce: return NotificationQueueEventType.Bounce;
                    case NotificationWebhookEventType.Deferred: return NotificationQueueEventType.Deferred;
                    case NotificationWebhookEventType.Delivered: return NotificationQueueEventType.Delivered;
                    case NotificationWebhookEventType.Dropped: return NotificationQueueEventType.Dropped;
                    case NotificationWebhookEventType.Processed: return NotificationQueueEventType.Processed;
                    default: return null;
                }
            }
        }
    }
}
