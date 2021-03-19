namespace EM.BusinessLogic.Notifications
{
    public interface IWebHookBodyReader
    {
        string GetNotificationId();
        string GetMessage();
    }
}
