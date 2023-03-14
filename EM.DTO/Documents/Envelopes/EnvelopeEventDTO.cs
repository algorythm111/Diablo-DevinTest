using System;

namespace EM.DTO.Documents
{
    public class EnvelopeEventDTO
    {
        public string EventType { get; set; }
        public string Message { get; set; }
        public string PerformedBy { get; set; }
        public DateTimeOffset? TimeStamp { get; set; }
        public int? EnvelopeRecipientId { get; set; }
        public int? NotificationQueueId { get; set; }
        public string NotificationTemplateCode { get; set; }
    }
}
