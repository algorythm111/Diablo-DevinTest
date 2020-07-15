using EM.BusinessLogic.Documents.Enums;
using System;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedPackageRecipientQuery : PackageRecipientQuery
    {
        public RecipientLinkType LinkType { get; set; }
        public EnvelopeStatus? EnvelopeStatus { get; set; }
        public DateTimeOffset? EnvelopeStatusLastModDateTime { get; set; }
        public int PackageRecipientId { get; set; }
        public int PackageRecipientLinkId { get; set; }
        public int? SequenceNumber { get; set; }
    }
}
