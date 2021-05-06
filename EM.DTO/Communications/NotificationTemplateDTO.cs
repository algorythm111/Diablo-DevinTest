namespace EM.DTO.Communications
{
    public class NotificationTemplateDTO
    {
        public int Id { get; set; }

        public string TemplateCode { get; set; }

        public string NotificationName { get; set; }

        public string NotificationSubject { get; set; }

        public string NotificationText { get; set; }

        public bool IsEnabled { get; set; }
    }
}
