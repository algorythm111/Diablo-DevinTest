using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Notifications.Enums;
using System.Collections.Generic;

namespace EM.BusinessLogic.Communications
{
    public class NotificationTemplate : BaseEntity
    {
        public string TemplateCode { get; set; }

        public string NotificationName { get; set; }

        public string NotificationSubject { get; set; }

        public string NotificationText { get; set; }

        public bool IsEnabled { get; set; }

        public IList<NotificationGroupCode> NotificationGroups { get; set; }
    }
}
