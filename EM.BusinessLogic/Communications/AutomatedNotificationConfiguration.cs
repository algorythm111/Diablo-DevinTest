using System.Collections.Generic;

namespace EM.BusinessLogic.Communications
{
    public class AutomatedNotificationConfiguration
    {
        public AutomatedNotificationConfiguration()
        {
            OnboardingNotifications = new List<NotificationConfiguration>();
        }

        // TODO Remove this property
        //public NotificationConfiguration OnboardingNotificationType { get; set; }

        public IList<NotificationConfiguration> OnboardingNotifications { get; set; }
    }
}