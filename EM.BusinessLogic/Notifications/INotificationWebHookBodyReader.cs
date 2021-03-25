using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Notifications
{
    public interface INotificationWebHookBodyReader
    {
        public List<INotificationWebHookEventReader> GetNotificationWebHookEventReaders();
    }

    public enum NotificationWebhookEventType
    {
        Processed,
        Dropped,
        Delivered,
        Deferred,
        Bounce,
        Blocked
    }

    public interface INotificationWebHookEventReader
    {
        string GetNotificationId();
        NotificationWebhookEventType? GetEventType();
        string GetEmail();
        string GetRaw();
        string GetOrigin();
        string GetRawEventType();
        DateTimeOffset GetEventTimestamp();
    }
}
