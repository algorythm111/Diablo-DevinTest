using EM.BusinessLogic.Notifications;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    // As we add more features that handle notification webhooks, we should
    // generalize this interface and the feature handlers should have a way of identifying
    // the handler they want
    public interface IDocumentManagementNotificationRepository
    {
        bool HasDocumentManagementNotification(INotificationWebHookBodyReader bodyReader);
        void HandleNotificationWebhook(INotificationWebHookBodyReader bodyReader);
    }
}
