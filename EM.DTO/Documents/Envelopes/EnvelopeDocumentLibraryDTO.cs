using System;

namespace EM.DTO.Documents.Envelopes
{
    public class EnvelopeDocumentLibraryDTO
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentFriendlyName { get; set; }
        public string RecipientLinkType { get; set; } // enum
        public string AttachedIdentifier { get; set; }
        public string PackageType { get; set; } //enum
        public string PackageName { get; set; }
        public string EnvelopeCode { get; set; }
        public string EnvelopeStatus { get; set; } // enum
        public DateTimeOffset? EnvelopeStatusDate { get; set; }
        public int? EnvelopeId { get; set; }
        public int PackageId { get; set; }
    }
}
