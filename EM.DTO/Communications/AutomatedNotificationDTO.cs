namespace EM.DTO.Communications
{
    public class AutomatedNotificationDTO
    {
        public string Description { get; set; }
        public bool Enabled { get; set; }
        public string Label { get; set; }
        public int TypeId { get; set; }
        public int TypeTemplateId { get; set; }
    }
}