namespace EM.BusinessLogic.Communications
{
    public class NotificationConfiguration
    {
        public int? AutomationId { get; set; }
        public string Description { get; set; }
        public string Label { get; set; }
        public int TypeId { get; set; }
        public int TypeTemplateId { get; set; }
        public bool Value { get; set; }
    }
}