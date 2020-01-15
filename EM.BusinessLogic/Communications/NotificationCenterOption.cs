using System.Collections.Generic;

namespace EM.BusinessLogic.Communications
{
    public class NotificationCenterOption
    {
        public NotificationCenterOption()
        {
            WorkflowItems = new List<WorkflowItem>();
            Roles = new Dictionary<int, string>();
            DefaultTemplates = new List<Notification>();
        }
        public List<WorkflowItem> WorkflowItems { get; set; }
        public Dictionary<int, string> Roles { get; set; }
        public List<Notification> DefaultTemplates { get; set; }
    }
}