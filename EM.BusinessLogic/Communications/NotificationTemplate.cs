using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Notifications.Enums;
using System.Collections.Generic;

namespace EM.BusinessLogic.Communications
{
    public class NotificationTemplate : BaseEntity
    {
        public string TemplateCode { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsSystem { get; set; }
        public string Body { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string Subject { get; set; }
        public IList<NotificationGroupCode> Groups { get; set; }
    }
}
