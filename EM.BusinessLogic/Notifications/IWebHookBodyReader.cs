namespace EM.BusinessLogic.Notifications
{
    public interface IWebHookBodyReader
    {
        public string GetNotificationId();
        public string GetMessage();
    }
}
