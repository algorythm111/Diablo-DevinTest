using System.Collections.Generic;

namespace EM.DTO.Communications
{
    public class NotificationCenterOptionDTO
    {
        public NotificationCenterOptionDTO()
        {
            WorkflowItems = new List<WorkflowItemDTO>();
            Roles = new Dictionary<int, string>();
            DefaultTemplates = new List<NotificationDTO>();
        }

        public List<WorkflowItemDTO> WorkflowItems { get; set; }
        public Dictionary<int, string> Roles { get; set; }
        public List<NotificationDTO> DefaultTemplates { get; set; }
    }
}