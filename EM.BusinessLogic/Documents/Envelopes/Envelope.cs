using EM.BusinessLogic.Documents.Enums;
using System.Collections.Generic;

namespace EM.BusinessLogic.Documents.Envelopes
{
    public class Envelope
    {
        public string ExternalId { get; set; }
        public EnvelopeStatus Status { get; set; }
        public List<EnvelopeDocument> Documents { get; set; }
        public List<EnvelopeRecipient> Recipients { get; set; }
    }
}