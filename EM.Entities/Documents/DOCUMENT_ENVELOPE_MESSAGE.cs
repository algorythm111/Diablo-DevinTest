using EM.DTO.Documents.Enums;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_ENVELOPE_MESSAGE
    {
        public EnvelopeMessageType EnvelopeMessageType { get; set; }
        public string DOCUMENTENVELOPEMESSAGECODE { get; set; }
        public string MESSAGE { get; set; }
    }
}
