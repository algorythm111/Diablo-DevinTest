using System.Collections.Generic;

namespace EM.BusinessLogic.Notifications
{
    public interface INotificationWebHookBodyReader
    {
        public List<INotificationWebHookEventReader> GetNotificationWebHookEventReaders();
    }

    public interface INotificationWebHookEventReader
    {
        string GetNotificationId();
        string GetMessage();

    }
}
