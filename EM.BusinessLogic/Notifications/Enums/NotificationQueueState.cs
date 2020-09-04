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
        Immediate,
        Processing
    }
}
