using EM.DTO.Documents.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EM.DTO.Documents
{
    public class PackageDTO : PackageBaseDTO
    {
        public int TotalCompleted { get; set; }
        public int TotalReleased { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public RecipientDynamicType? LinkedType { get; set; }
        public int TotalErrors { get; set; }
        public int TotalEnvelopeCount { get; set; }
        public int DocumentCount { get; set; }
    }
}
