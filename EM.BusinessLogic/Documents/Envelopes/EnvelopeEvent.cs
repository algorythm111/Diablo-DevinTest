using EM.DTO.Documents.Enums;
using System;

namespace EM.BusinessLogic.Documents.Envelopes
{
    public class EnvelopeEvent
    {
        public decimal CompanyId { get; protected internal set; }
        public decimal EnvelopeId { get; protected internal set; }
        public EnvelopeEventType EventType { get; set; }
        public bool IsValid { get; protected internal set; }
        public string Message { get; set; }
        public EnvelopeMessageType? MessageType { get; set; }
        public decimal? NotificationQueueId { get; set; }
        public string NotificationTemplateCode { get; set; }
        public string PerformedBy { get; set; }
        public decimal? EnvelopeRecipientId { get; set; }
        public DateTimeOffset? TimeStamp { get; set; }
        public string UserMessage { get; set; }
        public EnvelopeEventStatus? EnvelopeEventStatus { get; set; }
    }
}
