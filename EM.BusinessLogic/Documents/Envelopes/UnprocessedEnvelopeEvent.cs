using EM.BusinessLogic.Documents.Enums;
using System;

namespace EM.BusinessLogic.Documents.Queries
{
    public class UnprocessedEnvelopeEvent
    {
        public decimal DocumentEnvelopeEventId { get; set; }
        public decimal DocumentEnvelopeId { get; set; }
        public EnvelopeEventType EnvelopeEventType { get; set; }
        public decimal? EnvelopeRecipientId { get; set; }
        public DateTimeOffset TimeStamp { get; set; }
    }
}
