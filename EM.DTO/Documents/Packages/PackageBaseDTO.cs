using EM.DTO.Documents.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace EM.DTO.Documents
{
    public abstract class PackageBaseDTO
    {
        public decimal? Id { get; set; }
        public decimal? CompanyId { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public PackageType PackageType { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int? LastModUserId { get; set; }
        public DateTimeOffset? EffectiveDate { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public PackageStatus Status { get; set; }
        public bool? PublicToParticipantPortal { get; set; }
    }
}
