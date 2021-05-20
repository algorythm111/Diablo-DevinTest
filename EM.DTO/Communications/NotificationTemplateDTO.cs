using System.Collections.Generic;

namespace EM.DTO.Communications
{
    public class NotificationTemplateDTO
    {
        public int Id { get; set; }
        public bool IsDisableable { get; set; }
        public bool IsEditable { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsSystem { get; set; }
        public string Body { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string Subject { get; set; }
        public string TemplateCode { get; set; }
        public string TypeCode { get; set; }
        public IList<string> Groups { get; set; }
    }
}
