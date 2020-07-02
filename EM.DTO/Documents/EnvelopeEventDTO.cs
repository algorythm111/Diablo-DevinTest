using System;

namespace EM.DTO.Documents
{
    public class EnvelopeEventDTO
    {
        public string EventType { get; set; }
        public string Message { get; set; }
        public string MessageType { get; set; }
        public decimal? NotificationQueueId { get; set; }
        public string PerformedBy { get; set; }
        public decimal? EnvelopeRecipientId { get; set; }
        public DateTimeOffset? TimeStamp { get; set; }
    }
}
