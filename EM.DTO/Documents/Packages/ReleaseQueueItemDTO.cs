using EM.DTO.Documents.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace EM.DTO.Documents
{
    public class ReleaseQueueItemDTO
    {
        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime CreateDateTime { get; set; }

        [JsonConverter(typeof(IsoDateTimeConverter))]
        public DateTime StatusDateTime { get; set; }

        public int CompanyId { get; set; }
        public int EntityId { get; set; }
        public int PackageId { get; set; }
        public int Rank { get; set; }
        public int RoleId { get; set; }
        public int UserId { get; set; }
        public string PackageName { get; set; }
        public string CompanyName { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public QueueStatus Status { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public RecipientDynamicType RecipientDynamicType { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public RecipientLinkType? LinkType { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public PackageType PackageType { get; set; }
    }
}
