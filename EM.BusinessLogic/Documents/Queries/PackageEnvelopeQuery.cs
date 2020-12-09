using EM.DTO.Documents.Enums;
using System;

namespace EM.BusinessLogic.Documents.Queries
{
    public class PackageEnvelopeQuery
    {
        public int Id { get; set; }
        public DateTimeOffset EnvelopeStatusLastModDateTime { get; set; }
        public EnvelopeStatus EnvelopeStatus { get; set; }
        public int SequenceNumber { get; set; }
        public string ExternalId { get; set; }
        public int PackageId { get; set; }
        public int ReleaseId { get; set; }
        public string VendorUrl { get; set; }
    }
}
