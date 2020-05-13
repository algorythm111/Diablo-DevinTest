using System.Collections.Generic;

namespace EM.DTO.Communications
{
    public class AutomatedNotificationConfigDTO
    {
        //public AutomatedNotificationDTO OnboardingNotificationType { get; set; }
        public IList<AutomatedNotificationDTO> OnboardingNotifications { get; set; }
    }
}