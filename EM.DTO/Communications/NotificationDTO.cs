namespace EM.DTO.Communications
{
    public class NotificationDTO
    {
        public NotificationDTO()
        {
            WorkflowItem = new WorkflowItemDTO();
        }
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string NotificationEmailAddress { get; set; }
        public int NotificationMessageId { get; set; }
        public string FromAddress { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string EnableNotification { get; set; }
        public WorkflowItemDTO WorkflowItem { get; set; }
        public bool DisableDaysBeforeEvent { get; set; }
        public int DaysBeforeEvent { get; set; }
    }
}