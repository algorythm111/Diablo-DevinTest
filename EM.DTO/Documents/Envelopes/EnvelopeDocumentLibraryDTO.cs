using EM.DTO.Documents.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace EM.DTO.Documents.Envelopes
{
    public class EnvelopeDocumentLibraryDTO
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentFriendlyName { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public RecipientLinkType? RecipientLinkType { get; set; }
        public string AttachedIdentifier { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public PackageType PackageType { get; set; }
        public string PackageName { get; set; }
        public string EnvelopeCode { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public EnvelopeStatus EnvelopeStatus { get; set; }
        public DateTimeOffset EnvelopeStatusDate { get; set; }
        public int? EnvelopeId { get; set; }
        public int PackageId { get; set; }
        public string AttachedIdentifierSubCode { get; set; }
        public decimal EntityLinkId { get; set; }
        public DateTimeOffset CreateDateTime { get; set; }
    }
}
