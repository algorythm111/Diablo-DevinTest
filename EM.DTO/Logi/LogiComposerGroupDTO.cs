
using Newtonsoft.Json;

namespace EM.DTO.Logi
{
    public class LogiComposerGroupDTO
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("externalId")]
        public string ExternalId { get; set; } = string.Empty;

        [JsonProperty("accountId")]
        public string AccountId { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("roles")]
        public string[] Roles { get; set; }
    }
}
